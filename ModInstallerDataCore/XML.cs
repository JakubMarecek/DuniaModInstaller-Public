/* 
 * Mod Installer Dynamic Link Library
 * Copyright (C) 2020  Jakub Mareček (info@jakubmarecek.cz)
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with Mod Installer.  If not, see <https://www.gnu.org/licenses/>.
 */

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.XPath;

namespace ModInstallerDataCore
{
    public class MIXDocument
    {
        private MIXElement root;
        private MIXDeclaration declarationVal;
        string currentFile;

        public MIXDocument()
        {
            currentFile = "";
            HasDeclaration = false;
            root = new("root");
        }

        public MIXDocument(MIXDeclaration? declaration)
        {
            declarationVal = declaration;
            currentFile = "";
            HasDeclaration = true;
            root = new("root");
        }

        public static MIXDocument Load(System.IO.Stream stream, string logFile = "", bool pkgXML = false)
        {
            MIXDocument mIXDocument = new MIXDocument();

            System.IO.MemoryStream memoryStream = new System.IO.MemoryStream();
            stream.CopyTo(memoryStream);
            byte[] data = memoryStream.ToArray();

            string sourceXMLData = Encoding.UTF8.GetString(data).Trim(new char[] { '\uFEFF', '\u200B' });

            XDocument d = XDocument.Parse(sourceXMLData);

            if (d.Declaration != null)
                mIXDocument.declarationVal = new(d.Declaration.Version, d.Declaration.Encoding, d.Declaration.Standalone);

            mIXDocument.root = new("root");
            mIXDocument.root.ImportX(d.Root, pkgXML);

            mIXDocument.currentFile = "streamed" + (logFile != "" ? ", " + logFile : "");
            mIXDocument.VerifyDeclaration();
            return mIXDocument;
        }

        public static MIXDocument Load(string file)
        {
            MIXDocument mIXDocument = new MIXDocument();

            string sourceXMLData = Encoding.UTF8.GetString(System.IO.File.ReadAllBytes(file)).Trim(new char[] { '\uFEFF', '\u200B' });

            XDocument d = XDocument.Parse(sourceXMLData);

            if (d.Declaration != null)
                mIXDocument.declarationVal = new(d.Declaration.Version, d.Declaration.Encoding, d.Declaration.Standalone);

            mIXDocument.root = new("root");
            mIXDocument.root.ImportX(d.Root);

            mIXDocument.currentFile = file;
            mIXDocument.VerifyDeclaration();
            return mIXDocument;
        }

        public static MIXDocument Parse(string data, string logFile = "")
        {
            MIXDocument mIXDocument = new MIXDocument();

            string sourceXMLData = data.Trim(new char[] { '\uFEFF', '\u200B' });

            XDocument d = XDocument.Parse(sourceXMLData);

            if (d.Declaration != null)
                mIXDocument.declarationVal = new(d.Declaration.Version, d.Declaration.Encoding, d.Declaration.Standalone);

            mIXDocument.root = new("root");
            mIXDocument.root.ImportX(d.Root);

            mIXDocument.currentFile = "parsed" + (logFile != "" ? ", " + logFile : "");
            mIXDocument.VerifyDeclaration();
            return mIXDocument;
        }

        public static MIXDocument Parse(byte[] data)
        {
            return Parse(Encoding.UTF8.GetString(data));
        }

        public override string ToString()
        {
            XDocument d = new();

            if (declarationVal != null)
                d.Declaration = new(declarationVal.Version, declarationVal.Encoding, declarationVal.Standalone);

            XElement r = new("root");
            r.ImportMIX(root);
            d.Add(r);

            return d.ToString();
        }

        public void AddRoot(MIXElement content)
        {
            root = content;
        }

        public void Save(string fileName)
        {
            XDocument d = new();

            if (declarationVal != null)
                d.Declaration = new(declarationVal.Version, declarationVal.Encoding, declarationVal.Standalone);

            XElement r = new("root");
            r.ImportMIX(root);
            d.Add(r);

            d.Save(fileName);
        }

        public void Save(System.IO.Stream stream)
        {
            XDocument d = new();

            if (declarationVal != null)
                d.Declaration = new(declarationVal.Version, declarationVal.Encoding, declarationVal.Standalone);

            XElement r = new("root");
            r.ImportMIX(root);
            d.Add(r);

            d.Save(stream);
        }

        public MIXElement Root
        {
            get { return root; }
        }

        public MIXElement Element(string element)
        {
            if (root.Name == element)
                return root;
            else
                return null;
        }

        public bool HasDeclaration
        {
            get;
            private set;
        }

        private void VerifyDeclaration()
        {
            if (declarationVal == null)
            {
                Logging.Write("WARNING: Missing XML declaration in " + currentFile + "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                HasDeclaration = false;
            }
            HasDeclaration = true;
        }
    }

    public class MIXElement
    {
        private MIXElement parent;
        private string nameVal;
        private string valueVal;
        private List<object> contentVal;

        public MIXElement(string name)
        {
            nameVal = name;
            contentVal = new();
        }

        public MIXElement(MIXElement other)
        {
            nameVal = other.nameVal;
            contentVal = new();

            valueVal = other.Value;

            foreach (object obj in other.contentVal)
            {
                if (obj is MIXElement element)
                {
                    /*foreach (object objA in contentVal)
                        if (objA is string elementA)
                            contentVal.Remove(elementA);*/

                    valueVal = null;

                    contentVal.Add(new MIXElement(element) { Parent = this });
                }

                if (obj is MIXAttribute attribute)
                    contentVal.Add(new MIXAttribute(attribute) { Parent = this });

                /*if (obj is string)
                {
                    /*foreach (object objA in contentVal)
                        if (objA is MIXElement elementA)
                            contentVal.Remove(elementA);*

                    ClearAllMIXElemets();

                    contentVal.Add(obj);
                }*/
            }
        }

        public MIXElement(string name, params object?[] content)
        {
            nameVal = name;
            contentVal = new();

            foreach (object obj in content)
            {
                if (obj is MIXElement element)
                    element.Parent = this;

                if (obj is MIXAttribute attribute)
                    attribute.Parent = this;

                if (obj is string str)
                {
                    valueVal = str;
                    ClearAllMIXElemets();
                }

                contentVal.Add(obj);
            }
        }

        private void ClearAllMIXElemets()
        {
            for (int i = 0; i < contentVal.Count; i++)
            {
                if (contentVal[i] is MIXElement elm)
                {
                    elm.Remove();
                }
            }
        }

        public void Add(MIXElement content)
        {
            valueVal = null;
            content.Parent = this;
            contentVal.Add(content);
        }

        public void Add(MIXAttribute content)
        {
            content.Parent = this;
            contentVal.Add(content);
        }

        public void AddAfterSelf(MIXElement content)
        {
            if (parent == null) return;

            int pos = parent.contentVal.IndexOf(this);
            parent.contentVal.Insert(pos + 1, content);
            content.Parent = parent;
        }

        public void Remove()
        {
            //if (parent == null) return;

            //parent.contentVal.Remove(this);

            parent = null;
            nameVal = null;
            contentVal = null;
        }

        public void RemoveNodes()
        {
            contentVal.RemoveAll(a => a is MIXElement);
            //contentVal = new();
            valueVal = null;
        }

        public string Name
        {
            get { return nameVal; }
            set { nameVal = value; }
        }

        /*public MIXElement Parent
        {
            get { return parent; }
            set { parent = value; }
        }*/

        public MIXElement Parent
        {
            get { return parent; }
            private set { parent = value; }
        }

        /*public List<object> __INTERNAL_Objects
        {
            get { return contentVal; }
        }*/

        public XPathNavigator CreateNavigator()
        {
            XElement e = new("root");
            e.ImportMIX(this);
            return e.CreateNavigator();
        }

        public MIXAttribute Attribute(string attribute)
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXAttribute attr)
                {
                    if (attr.Name == attribute)
                        return attr;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXAttribute attr)
                    {
                        if (attr.Name == attribute)
                            return attr;
                    }
                }

            return null;
        }

        public MIXElement Element(string element)
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXElement elm)
                {
                    if (elm.Name == element)
                        return elm;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXElement elm)
                    {
                        if (elm.Name == element)
                            return elm;
                    }
                }

            return null;
        }

        public IEnumerable<MIXElement> Elements()
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXElement elm)
                {
                    yield return elm;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXElement elm)
                    {
                        if (elm.Name != null)
                            yield return elm;
                    }
                }
        }

        public IEnumerable<MIXElement> Elements(string element)
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXElement elm)
                {
                    if (elm.Name == element)
                        yield return elm;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXElement elm)
                    {
                        if (elm.Name == element)
                            yield return elm;
                    }
                }
        }

        public IEnumerable<MIXAttribute> Attributes()
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXAttribute attr)
                {
                    yield return attr;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXAttribute attr)
                    {
                        if (attr.Name != null)
                            yield return attr;
                    }
                }
        }

        public IEnumerable<MIXAttribute> Attributes(string element)
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXAttribute attr)
                {
                    if (attr.Name == element)
                        yield return attr;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXAttribute attr)
                    {
                        if (attr.Name == element)
                            yield return attr;
                    }
                }
        }

        public IEnumerable<MIXElement> Descendants()
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXElement elm)
                {
                    yield return elm;

                    foreach (MIXElement mIXElement in elm.Descendants())
                        yield return mIXElement;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXElement elm)
                    {
                        if (elm.Name != null)
                        {
                            yield return elm;

                            foreach (MIXElement mIXElement in elm.Descendants())
                                yield return mIXElement;
                        }
                    }
                }
        }

        public IEnumerable<MIXElement> Descendants(string element)
        {
            /*foreach (object obj in contentVal)
            {
                if (obj is MIXElement elm)
                {
                    if (elm.Name == element)
                        yield return elm;

                    foreach (MIXElement mIXElement in elm.Descendants(element))
                        yield return mIXElement;
                }
            }*/

            if (nameVal != null)
                for (int i = 0; i < contentVal.Count; i++)
                {
                    if (contentVal[i] is MIXElement elm)
                    {
                        if (elm.Name == element)
                            yield return elm;

                        if (elm.Name != null)
                            foreach (MIXElement mIXElement in elm.Descendants(element))
                                yield return mIXElement;
                    }
                }
        }

        public string Value
        {
            get
            {
                /*foreach (object obj in contentVal)
                {
                    if (obj is string str)
                    {
                        return str;
                    }
                }*/

                return valueVal;
            }
            set
            {
                /*foreach (object objA in contentVal)
                    if (objA is MIXElement elementA)
                        contentVal.Remove(elementA);*/

                ClearAllMIXElemets();

                valueVal = value;
            }
        }

        private byte[] binaryValue;

        public byte[] ValueBinary
        {
            get { return binaryValue; }
            set { binaryValue = value; }
        }

        private uint uintHash;

        public uint HashUInt
        {
            get { return uintHash; }
            set { uintHash = value; }
        }

        public void ImportX(XElement root, bool pkgXML = false)
        {
            nameVal = root.Name.ToString();
            valueVal = root.Value ?? "";

            bool hasHash = false;
            foreach (XAttribute attr in root.Attributes())
            {
                contentVal.Add(new MIXAttribute(attr.Name.ToString(), attr.Value));

                if (attr.Name.ToString() == "hash") hasHash = true;
            }

            if (pkgXML)
            {
                /*foreach (object obj in contentVal)
                {
                    if (obj is MIXAttribute attr)
                    {
                        if (attr.Name.StartsWith("value-")) attr.Remove();
                        if (attr.Name == "name" && hasHash) attr.Remove();
                    }
                }*/

                contentVal.RemoveAll(a => a is MIXAttribute attr && (attr.Name.StartsWith("value-") || attr.Name == "name" && hasHash));
            }

            if (root.Elements().Any())
            {
                valueVal = null;

                foreach (XElement elm in root.Elements())
                {
                    MIXElement c = new(elm.Name.ToString());
                    c.Parent = this;
                    c.ImportX(elm, pkgXML);
                    contentVal.Add(c);
                }
            }
        }
    }

    public class MIXDeclaration
    {
        private string versionVal;
        private string encodingVal;
        private string standaloneVal;

        public MIXDeclaration(string? version, string? encoding, string? standalone)
        {
            this.versionVal = version;
            this.encodingVal = encoding;
            this.standaloneVal = standalone;
        }

        public string Version
        {
            get { return versionVal; }
        }

        public string Encoding
        {
            get { return encodingVal; }
        }

        public string Standalone
        {
            get { return standaloneVal; }
        }
    }

    public class MIXAttribute
    {
        private MIXElement parent;
        private string nameVal;
        private string valueVal;

        public MIXAttribute(string name, object? content)
        {
            nameVal = name;
            valueVal = content.ToString();
        }

        public MIXAttribute(MIXAttribute other)
        {
            nameVal = other.nameVal;
            valueVal = other.valueVal;
        }

        public void Remove()
        {
            //if (parent == null) return;

            //parent.__INTERNAL_Objects.Remove(this);

            parent = null;
            nameVal = null;
            valueVal = null;
        }

        public string Name
        {
            get { return  nameVal; }
        }

        public string Value
        {
            get { return valueVal; }
            set { valueVal = value; }
        }

        public MIXElement Parent
        {
            get { return parent; }
            set { parent = value; }
        }
    }

    public static class XElementExtensions
    {
        public static void ImportMIX(this XElement main, MIXElement root)
        {
            main.Name = root.Name;
            main.Value = root.Value ?? "";

            foreach (MIXAttribute attr in root.Attributes())
            {
                if (attr.Name == null) continue;

                main.Add(new XAttribute(attr.Name.ToString(), attr.Value));
            }

            if (root.Elements().Any())
                foreach (MIXElement elm in root.Elements())
                {
                    if (elm.Name == null) continue;

                    XElement c = new(elm.Name.ToString());
                    c.ImportMIX(elm);
                    main.Add(c);
                }
        }
    }

    public static class Extensions
    {
        public static void Remove(this IEnumerable<MIXAttribute?> source)
        {
            foreach (var item in source)
            {
                item.Remove();
            }
        }

        public static void Remove(this IEnumerable<MIXElement?> source)
        {
            foreach (var item in source)
            {
                item.Remove();
            }
        }

        public static IEnumerable<MIXAttribute> Attributes(this IEnumerable<MIXElement?> source)
        {
            foreach (var element in source)
            {
                foreach (var attribute in element.Attributes())
                {
                    yield return attribute;
                }
            }
        }

        public static IEnumerable<MIXAttribute> Attributes(this IEnumerable<MIXElement?> source, string name)
        {
            foreach (var element in source)
            {
                foreach (var attribute in element.Attributes(name))
                {
                    yield return attribute;
                }
            }
        }

        public static IEnumerable<MIXElement> Descendants<T>(this IEnumerable<T?> source) where T : MIXElement
        {
            foreach (var element in source)
            {
                foreach (var element1 in element.Descendants())
                {
                    yield return element1;
                }
            }
        }
    }
}

/*
using System.Collections.Generic;
using System.Linq;

namespace ModInstallerData
{
    public partial class MIXDocument : System.Xml.Linq.XDocument
    {
        public MIXDocument() : base() { }

        public MIXDocument(System.Xml.Linq.XDocument other) : base(other) { }

        public MIXDocument(MIXDeclaration? declaration, params object?[] content) : base(declaration, content) { }

        public static new MIXDocument Load(System.IO.Stream stream)
        {
            return new MIXDocument(System.Xml.Linq.XDocument.Load(stream));
        }

        public static new MIXDocument Load(string file)
        {
            return new MIXDocument(System.Xml.Linq.XDocument.Load(file));
        }

        public static new MIXDocument Parse(string text)
        {
            return new MIXDocument(System.Xml.Linq.XDocument.Parse(text));
        }

        public new MIXElement? Element(System.Xml.Linq.XName name) { return new MIXElement(base.Element(name)); }

        public new MIXDeclaration Declaration
        {
            get
            {
                return new MIXDeclaration(base.Declaration);
            }
        }

        public new MIXElement Root
        {
            get
            {
                return new MIXElement(base.Root);
            }
        }

        public new IEnumerable<MIXElement> Descendants(System.Xml.Linq.XName? name)
        {
            var elements = base.Descendants(name);

            foreach (var element in elements)
            {
                yield return new MIXElement(element);
            }
        }
    }

    public partial class MIXDeclaration : System.Xml.Linq.XDeclaration
    {
        public MIXDeclaration(System.Xml.Linq.XDeclaration other) : base(other) { }

        public MIXDeclaration(string? version, string? encoding, string? standalone) : base(version, encoding, standalone) { }
    }

    public partial class MIXElement : System.Xml.Linq.XElement
    {
        public MIXElement(System.Xml.Linq.XElement other) : base(other) { }

        public MIXElement(System.Xml.Linq.XName name) : base(name) { }

        public MIXElement(System.Xml.Linq.XName name, object? content) : base(name, content) { }

        public MIXElement(System.Xml.Linq.XName name, params object?[] content) : base(name, content) { }

        public new void Add(object? content) { base.Add(content); }

        public new MIXElement? Element(System.Xml.Linq.XName name)
        {
            var b = base.Element(name);
            
            if (b != null)
            {
                var n = new MIXElement(b);
                
                n.Parent = this;
                return n;
            }
            
            return null;
        }

        public new MIXElement? Parent { get; set; }

        public new MIXAttribute Attribute(System.Xml.Linq.XName name)
        {
            return new MIXAttribute(base.Attribute(name));
        }

        public new IEnumerable<MIXElement> Elements()
        {
            var elements = base.Elements();

            foreach (var element in elements)
            {
                yield return new MIXElement(element) { Parent = this };
            }
        }

        public new IEnumerable<MIXElement> Elements(System.Xml.Linq.XName? name)
        {
            var elements = base.Elements(name);

            foreach (var element in elements)
            {
                yield return new MIXElement(element) { Parent = this };
            }
        }

        public new IEnumerable<MIXElement> Descendants()
        {
            var elements = base.Descendants();

            foreach (var element in elements)
            {
                yield return new MIXElement(element) { Parent = this };
            }
        }

        public new IEnumerable<MIXElement> Descendants(System.Xml.Linq.XName? name)
        {
            var elements = base.Descendants(name);

            foreach (var element in elements)
            {
                yield return new MIXElement(element) { Parent = this };
            }
        }

        public new IEnumerable<MIXAttribute> Attributes()
        {
            var elements = base.Attributes();

            foreach (var element in elements)
            {
                yield return new MIXAttribute(element) { Parent = this };
            }
        }
    }

    public partial class MIXAttribute : System.Xml.Linq.XAttribute
    {
        public MIXAttribute(System.Xml.Linq.XAttribute other) : base(other) { }

        public MIXAttribute(System.Xml.Linq.XName name, object value) : base(name, value) { }

        public new MIXElement? Parent { get; set; }
    }

    public static partial class Extensions
    {
        public static void Remove(this IEnumerable<MIXAttribute?> source)
        {
            foreach (var item in source)
            {
                item.Remove();
            }
        }

        public static void Remove(this IEnumerable<MIXElement?> source)
        {
            foreach (var item in source)
            {
                item.Remove();
            }
        }

        public static IEnumerable<MIXAttribute> Attributes(this IEnumerable<MIXElement?> source)
        {
            foreach (var element in source)
            {
                foreach (var attribute in element.Attributes())
                {
                    yield return new MIXAttribute(attribute);
                }
            }
        }

        public static IEnumerable<MIXAttribute> Attributes(this IEnumerable<MIXElement?> source, System.Xml.Linq.XName? name)
        {
            foreach (var element in source)
            {
                foreach (var attribute in element.Attributes(name))
                {
                    yield return new MIXAttribute(attribute);
                }
            }
        }

        public static IEnumerable<MIXElement> Descendants<T>(this IEnumerable<T?> source) where T : MIXElement
        {
            foreach (var element in source)
            {
                foreach (var element1 in element.Elements())
                {
                    yield return new MIXElement(element1);
                }
            }
        }
    }
}*/

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// ------------------------------------------------------------------------------
// Changes to this file must follow the https://aka.ms/api-review process.
// ------------------------------------------------------------------------------
/*
namespace System.Xml.Linq
{
    public static partial class Extensions
    {
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> AncestorsAndSelf(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> AncestorsAndSelf(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source, System.Xml.Linq.XName? name) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Ancestors<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XNode { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Ancestors<T>(this System.Collections.Generic.IEnumerable<T?> source, System.Xml.Linq.XName? name) where T : System.Xml.Linq.XNode { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> Attributes(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> Attributes(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source, System.Xml.Linq.XName? name) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> DescendantNodesAndSelf(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> DescendantNodes<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XContainer { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> DescendantsAndSelf(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> DescendantsAndSelf(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement?> source, System.Xml.Linq.XName? name) { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XContainer { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants<T>(this System.Collections.Generic.IEnumerable<T?> source, System.Xml.Linq.XName? name) where T : System.Xml.Linq.XContainer { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XContainer { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements<T>(this System.Collections.Generic.IEnumerable<T?> source, System.Xml.Linq.XName? name) where T : System.Xml.Linq.XContainer { throw null; }
        public static System.Collections.Generic.IEnumerable<T> InDocumentOrder<T>(this System.Collections.Generic.IEnumerable<T> source) where T : System.Xml.Linq.XNode? { throw null; }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> Nodes<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XContainer { throw null; }
        public static void Remove(this System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute?> source) { }
        public static void Remove<T>(this System.Collections.Generic.IEnumerable<T?> source) where T : System.Xml.Linq.XNode { }
    }
    [System.FlagsAttribute]
    public enum LoadOptions
    {
        None = 0,
        PreserveWhitespace = 1,
        SetBaseUri = 2,
        SetLineInfo = 4,
    }
    [System.FlagsAttribute]
    public enum ReaderOptions
    {
        None = 0,
        OmitDuplicateNamespaces = 1,
    }
    [System.FlagsAttribute]
    public enum SaveOptions
    {
        None = 0,
        DisableFormatting = 1,
        OmitDuplicateNamespaces = 2,
    }
    [System.ComponentModel.TypeDescriptionProviderAttribute("MS.Internal.Xml.Linq.ComponentModel.XTypeDescriptionProvider`1[[System.Xml.Linq.XAttribute, System.Xml.Linq, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]],System.ComponentModel.TypeConverter")]
    public partial class XAttribute : System.Xml.Linq.XObject
    {
        public XAttribute(System.Xml.Linq.XAttribute other) { }
        public XAttribute(System.Xml.Linq.XName name, object value) { }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> EmptySequence { get { throw null; } }
        public bool IsNamespaceDeclaration { get { throw null; } }
        public System.Xml.Linq.XName Name { get { throw null; } }
        public System.Xml.Linq.XAttribute? NextAttribute { get { throw null; } }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public System.Xml.Linq.XAttribute? PreviousAttribute { get { throw null; } }
        public string Value { get { throw null; } set { } }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator bool(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.DateTime(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.DateTimeOffset(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator decimal(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator double(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.Guid(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator int(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator long(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator bool?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator System.DateTimeOffset?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator System.DateTime?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator decimal?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator double?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator System.Guid?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator int?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator long?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator float?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator System.TimeSpan?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator uint?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator ulong?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator float(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("attribute")]
        public static explicit operator string?(System.Xml.Linq.XAttribute? attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.TimeSpan(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator uint(System.Xml.Linq.XAttribute attribute) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator ulong(System.Xml.Linq.XAttribute attribute) { throw null; }
        public void Remove() { }
        public void SetValue(object value) { }
        public override string ToString() { throw null; }
    }
    public partial class XCData : System.Xml.Linq.XText
    {
        public XCData(string value) : base(default(string)) { }
        public XCData(System.Xml.Linq.XCData other) : base(default(string)) { }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public partial class XComment : System.Xml.Linq.XNode
    {
        public XComment(string value) { }
        public XComment(System.Xml.Linq.XComment other) { }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public string Value { get { throw null; } set { } }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public abstract partial class XContainer : System.Xml.Linq.XNode
    {
        internal XContainer() { }
        public System.Xml.Linq.XNode? FirstNode { get { throw null; } }
        public System.Xml.Linq.XNode? LastNode { get { throw null; } }
        public void Add(object? content) { }
        public void Add(params object?[] content) { }
        public void AddFirst(object? content) { }
        public void AddFirst(params object?[] content) { }
        public System.Xml.XmlWriter CreateWriter() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> DescendantNodes() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants(System.Xml.Linq.XName? name) { throw null; }
        public System.Xml.Linq.XElement? Element(System.Xml.Linq.XName name) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements(System.Xml.Linq.XName? name) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> Nodes() { throw null; }
        public void RemoveNodes() { }
        public void ReplaceNodes(object? content) { }
        public void ReplaceNodes(params object?[] content) { }
    }
    public partial class XDeclaration
    {
        public XDeclaration(string? version, string? encoding, string? standalone) { }
        public XDeclaration(System.Xml.Linq.XDeclaration other) { }
        public string? Encoding { get { throw null; } set { } }
        public string? Standalone { get { throw null; } set { } }
        public string? Version { get { throw null; } set { } }
        public override string ToString() { throw null; }
    }
    public partial class XDocument : System.Xml.Linq.XContainer
    {
        public XDocument() { }
        public XDocument(params object?[] content) { }
        public XDocument(System.Xml.Linq.XDeclaration? declaration, params object?[] content) { }
        public XDocument(System.Xml.Linq.XDocument other) { }
        public System.Xml.Linq.XDeclaration? Declaration { get { throw null; } set { } }
        public System.Xml.Linq.XDocumentType? DocumentType { get { throw null; } }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public System.Xml.Linq.XElement? Root { get { throw null; } }
        public static System.Xml.Linq.XDocument Load(System.IO.Stream stream) { throw null; }
        public static System.Xml.Linq.XDocument Load(System.IO.Stream stream, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XDocument Load(System.IO.TextReader textReader) { throw null; }
        public static System.Xml.Linq.XDocument Load(System.IO.TextReader textReader, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XDocument Load([System.Diagnostics.CodeAnalysis.StringSyntaxAttribute("Uri")] string uri) { throw null; }
        public static System.Xml.Linq.XDocument Load([System.Diagnostics.CodeAnalysis.StringSyntaxAttribute("Uri")] string uri, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XDocument Load(System.Xml.XmlReader reader) { throw null; }
        public static System.Xml.Linq.XDocument Load(System.Xml.XmlReader reader, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XDocument> LoadAsync(System.IO.Stream stream, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XDocument> LoadAsync(System.IO.TextReader textReader, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XDocument> LoadAsync(System.Xml.XmlReader reader, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public static System.Xml.Linq.XDocument Parse(string text) { throw null; }
        public static System.Xml.Linq.XDocument Parse(string text, System.Xml.Linq.LoadOptions options) { throw null; }
        public void Save(System.IO.Stream stream) { }
        public void Save(System.IO.Stream stream, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.IO.TextWriter textWriter) { }
        public void Save(System.IO.TextWriter textWriter, System.Xml.Linq.SaveOptions options) { }
        public void Save(string fileName) { }
        public void Save(string fileName, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.Xml.XmlWriter writer) { }
        public System.Threading.Tasks.Task SaveAsync(System.IO.Stream stream, System.Xml.Linq.SaveOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public System.Threading.Tasks.Task SaveAsync(System.IO.TextWriter textWriter, System.Xml.Linq.SaveOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public System.Threading.Tasks.Task SaveAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public partial class XDocumentType : System.Xml.Linq.XNode
    {
        public XDocumentType(string name, string? publicId, string? systemId, string? internalSubset) { }
        public XDocumentType(System.Xml.Linq.XDocumentType other) { }
        public string? InternalSubset { get { throw null; } set { } }
        public string Name { get { throw null; } set { } }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public string? PublicId { get { throw null; } set { } }
        public string? SystemId { get { throw null; } set { } }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    [System.ComponentModel.TypeDescriptionProviderAttribute("MS.Internal.Xml.Linq.ComponentModel.XTypeDescriptionProvider`1[[System.Xml.Linq.XElement, System.Xml.Linq, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]],System.ComponentModel.TypeConverter")]
    [System.Xml.Serialization.XmlSchemaProviderAttribute(null, IsAny = true)]
    public partial class XElement : System.Xml.Linq.XContainer, System.Xml.Serialization.IXmlSerializable
    {
        public XElement(System.Xml.Linq.XElement other) { }
        public XElement(System.Xml.Linq.XName name) { }
        public XElement(System.Xml.Linq.XName name, object? content) { }
        public XElement(System.Xml.Linq.XName name, params object?[] content) { }
        public XElement(System.Xml.Linq.XStreamingElement other) { }
        public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> EmptySequence { get { throw null; } }
        public System.Xml.Linq.XAttribute? FirstAttribute { get { throw null; } }
        public bool HasAttributes { get { throw null; } }
        public bool HasElements { get { throw null; } }
        public bool IsEmpty { get { throw null; } }
        public System.Xml.Linq.XAttribute? LastAttribute { get { throw null; } }
        public System.Xml.Linq.XName Name { get { throw null; } set { } }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public string Value { get { throw null; } set { } }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> AncestorsAndSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> AncestorsAndSelf(System.Xml.Linq.XName? name) { throw null; }
        public System.Xml.Linq.XAttribute? Attribute(System.Xml.Linq.XName name) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> Attributes() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> Attributes(System.Xml.Linq.XName? name) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> DescendantNodesAndSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> DescendantsAndSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> DescendantsAndSelf(System.Xml.Linq.XName? name) { throw null; }
        public System.Xml.Linq.XNamespace GetDefaultNamespace() { throw null; }
        public System.Xml.Linq.XNamespace? GetNamespaceOfPrefix(string prefix) { throw null; }
        public string? GetPrefixOfNamespace(System.Xml.Linq.XNamespace ns) { throw null; }
        public static System.Xml.Linq.XElement Load(System.IO.Stream stream) { throw null; }
        public static System.Xml.Linq.XElement Load(System.IO.Stream stream, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XElement Load(System.IO.TextReader textReader) { throw null; }
        public static System.Xml.Linq.XElement Load(System.IO.TextReader textReader, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XElement Load([System.Diagnostics.CodeAnalysis.StringSyntaxAttribute("Uri")] string uri) { throw null; }
        public static System.Xml.Linq.XElement Load([System.Diagnostics.CodeAnalysis.StringSyntaxAttribute("Uri")] string uri, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Xml.Linq.XElement Load(System.Xml.XmlReader reader) { throw null; }
        public static System.Xml.Linq.XElement Load(System.Xml.XmlReader reader, System.Xml.Linq.LoadOptions options) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XElement> LoadAsync(System.IO.Stream stream, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XElement> LoadAsync(System.IO.TextReader textReader, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XElement> LoadAsync(System.Xml.XmlReader reader, System.Xml.Linq.LoadOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator bool(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.DateTime(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.DateTimeOffset(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator decimal(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator double(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.Guid(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator int(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator long(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator bool?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator System.DateTimeOffset?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator System.DateTime?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator decimal?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator double?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator System.Guid?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator int?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator long?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator float?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator System.TimeSpan?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator uint?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator ulong?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator float(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("element")]
        public static explicit operator string?(System.Xml.Linq.XElement? element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator System.TimeSpan(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator uint(System.Xml.Linq.XElement element) { throw null; }
        [System.CLSCompliantAttribute(false)]
        public static explicit operator ulong(System.Xml.Linq.XElement element) { throw null; }
        public static System.Xml.Linq.XElement Parse(string text) { throw null; }
        public static System.Xml.Linq.XElement Parse(string text, System.Xml.Linq.LoadOptions options) { throw null; }
        public void RemoveAll() { }
        public void RemoveAttributes() { }
        public void ReplaceAll(object? content) { }
        public void ReplaceAll(params object?[] content) { }
        public void ReplaceAttributes(object? content) { }
        public void ReplaceAttributes(params object?[] content) { }
        public void Save(System.IO.Stream stream) { }
        public void Save(System.IO.Stream stream, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.IO.TextWriter textWriter) { }
        public void Save(System.IO.TextWriter textWriter, System.Xml.Linq.SaveOptions options) { }
        public void Save(string fileName) { }
        public void Save(string fileName, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.Xml.XmlWriter writer) { }
        public System.Threading.Tasks.Task SaveAsync(System.IO.Stream stream, System.Xml.Linq.SaveOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public System.Threading.Tasks.Task SaveAsync(System.IO.TextWriter textWriter, System.Xml.Linq.SaveOptions options, System.Threading.CancellationToken cancellationToken) { throw null; }
        public System.Threading.Tasks.Task SaveAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
        public void SetAttributeValue(System.Xml.Linq.XName name, object? value) { }
        public void SetElementValue(System.Xml.Linq.XName name, object? value) { }
        public void SetValue(object value) { }
        System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { throw null; }
        void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader) { }
        void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer) { }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public sealed partial class XName : System.IEquatable<System.Xml.Linq.XName>, System.Runtime.Serialization.ISerializable
    {
        internal XName() { }
        public string LocalName { get { throw null; } }
        public System.Xml.Linq.XNamespace Namespace { get { throw null; } }
        public string NamespaceName { get { throw null; } }
        public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhenAttribute(true)] object? obj) { throw null; }
        public static System.Xml.Linq.XName Get(string expandedName) { throw null; }
        public static System.Xml.Linq.XName Get(string localName, string namespaceName) { throw null; }
        public override int GetHashCode() { throw null; }
        public static bool operator ==(System.Xml.Linq.XName? left, System.Xml.Linq.XName? right) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("expandedName")]
        public static implicit operator System.Xml.Linq.XName?(string? expandedName) { throw null; }
        public static bool operator !=(System.Xml.Linq.XName? left, System.Xml.Linq.XName? right) { throw null; }
        bool System.IEquatable<System.Xml.Linq.XName>.Equals(System.Xml.Linq.XName? other) { throw null; }
        void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context) { }
        public override string ToString() { throw null; }
    }
    public sealed partial class XNamespace
    {
        internal XNamespace() { }
        public string NamespaceName { get { throw null; } }
        public static System.Xml.Linq.XNamespace None { get { throw null; } }
        public static System.Xml.Linq.XNamespace Xml { get { throw null; } }
        public static System.Xml.Linq.XNamespace Xmlns { get { throw null; } }
        public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhenAttribute(true)] object? obj) { throw null; }
        public static System.Xml.Linq.XNamespace Get(string namespaceName) { throw null; }
        public override int GetHashCode() { throw null; }
        public System.Xml.Linq.XName GetName(string localName) { throw null; }
        public static System.Xml.Linq.XName operator +(System.Xml.Linq.XNamespace ns, string localName) { throw null; }
        public static bool operator ==(System.Xml.Linq.XNamespace? left, System.Xml.Linq.XNamespace? right) { throw null; }
        [System.CLSCompliantAttribute(false)]
        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute("namespaceName")]
        public static implicit operator System.Xml.Linq.XNamespace?(string? namespaceName) { throw null; }
        public static bool operator !=(System.Xml.Linq.XNamespace? left, System.Xml.Linq.XNamespace? right) { throw null; }
        public override string ToString() { throw null; }
    }
    public abstract partial class XNode : System.Xml.Linq.XObject
    {
        internal XNode() { }
        public static System.Xml.Linq.XNodeDocumentOrderComparer DocumentOrderComparer { get { throw null; } }
        public static System.Xml.Linq.XNodeEqualityComparer EqualityComparer { get { throw null; } }
        public System.Xml.Linq.XNode? NextNode { get { throw null; } }
        public System.Xml.Linq.XNode? PreviousNode { get { throw null; } }
        public void AddAfterSelf(object? content) { }
        public void AddAfterSelf(params object?[] content) { }
        public void AddBeforeSelf(object? content) { }
        public void AddBeforeSelf(params object?[] content) { }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Ancestors() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Ancestors(System.Xml.Linq.XName? name) { throw null; }
        public static int CompareDocumentOrder(System.Xml.Linq.XNode? n1, System.Xml.Linq.XNode? n2) { throw null; }
        public System.Xml.XmlReader CreateReader() { throw null; }
        public System.Xml.XmlReader CreateReader(System.Xml.Linq.ReaderOptions readerOptions) { throw null; }
        public static bool DeepEquals(System.Xml.Linq.XNode? n1, System.Xml.Linq.XNode? n2) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> ElementsAfterSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> ElementsAfterSelf(System.Xml.Linq.XName? name) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> ElementsBeforeSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> ElementsBeforeSelf(System.Xml.Linq.XName? name) { throw null; }
        public bool IsAfter(System.Xml.Linq.XNode? node) { throw null; }
        public bool IsBefore(System.Xml.Linq.XNode? node) { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> NodesAfterSelf() { throw null; }
        public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> NodesBeforeSelf() { throw null; }
        public static System.Xml.Linq.XNode ReadFrom(System.Xml.XmlReader reader) { throw null; }
        public static System.Threading.Tasks.Task<System.Xml.Linq.XNode> ReadFromAsync(System.Xml.XmlReader reader, System.Threading.CancellationToken cancellationToken) { throw null; }
        public void Remove() { }
        public void ReplaceWith(object? content) { }
        public void ReplaceWith(params object?[] content) { }
        public override string ToString() { throw null; }
        public string ToString(System.Xml.Linq.SaveOptions options) { throw null; }
        public abstract void WriteTo(System.Xml.XmlWriter writer);
        public abstract System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken);
    }
    public sealed partial class XNodeDocumentOrderComparer : System.Collections.Generic.IComparer<System.Xml.Linq.XNode?>, System.Collections.IComparer
    {
        public XNodeDocumentOrderComparer() { }
        public int Compare(System.Xml.Linq.XNode? x, System.Xml.Linq.XNode? y) { throw null; }
        int System.Collections.IComparer.Compare(object? x, object? y) { throw null; }
    }
    public sealed partial class XNodeEqualityComparer : System.Collections.Generic.IEqualityComparer<System.Xml.Linq.XNode>, System.Collections.IEqualityComparer
    {
        public XNodeEqualityComparer() { }
        public bool Equals(System.Xml.Linq.XNode? x, System.Xml.Linq.XNode? y) { throw null; }
        public int GetHashCode(System.Xml.Linq.XNode obj) { throw null; }
        bool System.Collections.IEqualityComparer.Equals(object? x, object? y) { throw null; }
        int System.Collections.IEqualityComparer.GetHashCode(object obj) { throw null; }
    }
    public abstract partial class XObject : System.Xml.IXmlLineInfo
    {
        internal XObject() { }
        public string BaseUri { get { throw null; } }
        public System.Xml.Linq.XDocument? Document { get { throw null; } }
        public abstract System.Xml.XmlNodeType NodeType { get; }
        public System.Xml.Linq.XElement? Parent { get { throw null; } }
        int System.Xml.IXmlLineInfo.LineNumber { get { throw null; } }
        int System.Xml.IXmlLineInfo.LinePosition { get { throw null; } }
        public event System.EventHandler<System.Xml.Linq.XObjectChangeEventArgs> Changed { add { } remove { } }
        public event System.EventHandler<System.Xml.Linq.XObjectChangeEventArgs> Changing { add { } remove { } }
        public void AddAnnotation(object annotation) { }
        public object? Annotation(System.Type type) { throw null; }
        public System.Collections.Generic.IEnumerable<object> Annotations(System.Type type) { throw null; }
        public System.Collections.Generic.IEnumerable<T> Annotations<T>() where T : class { throw null; }
        public T? Annotation<T>() where T : class { throw null; }
        public void RemoveAnnotations(System.Type type) { }
        public void RemoveAnnotations<T>() where T : class { }
        bool System.Xml.IXmlLineInfo.HasLineInfo() { throw null; }
    }
    public enum XObjectChange
    {
        Add = 0,
        Remove = 1,
        Name = 2,
        Value = 3,
    }
    public partial class XObjectChangeEventArgs : System.EventArgs
    {
        public static readonly System.Xml.Linq.XObjectChangeEventArgs Add;
        public static readonly System.Xml.Linq.XObjectChangeEventArgs Name;
        public static readonly System.Xml.Linq.XObjectChangeEventArgs Remove;
        public static readonly System.Xml.Linq.XObjectChangeEventArgs Value;
        public XObjectChangeEventArgs(System.Xml.Linq.XObjectChange objectChange) { }
        public System.Xml.Linq.XObjectChange ObjectChange { get { throw null; } }
    }
    public partial class XProcessingInstruction : System.Xml.Linq.XNode
    {
        public XProcessingInstruction(string target, string data) { }
        public XProcessingInstruction(System.Xml.Linq.XProcessingInstruction other) { }
        public string Data { get { throw null; } set { } }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public string Target { get { throw null; } set { } }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
    public partial class XStreamingElement
    {
        public XStreamingElement(System.Xml.Linq.XName name) { }
        public XStreamingElement(System.Xml.Linq.XName name, object? content) { }
        public XStreamingElement(System.Xml.Linq.XName name, params object?[] content) { }
        public System.Xml.Linq.XName Name { get { throw null; } set { } }
        public void Add(object? content) { }
        public void Add(params object?[] content) { }
        public void Save(System.IO.Stream stream) { }
        public void Save(System.IO.Stream stream, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.IO.TextWriter textWriter) { }
        public void Save(System.IO.TextWriter textWriter, System.Xml.Linq.SaveOptions options) { }
        public void Save(string fileName) { }
        public void Save(string fileName, System.Xml.Linq.SaveOptions options) { }
        public void Save(System.Xml.XmlWriter writer) { }
        public override string ToString() { throw null; }
        public string ToString(System.Xml.Linq.SaveOptions options) { throw null; }
        public void WriteTo(System.Xml.XmlWriter writer) { }
    }
    public partial class XText : System.Xml.Linq.XNode
    {
        public XText(string value) { }
        public XText(System.Xml.Linq.XText other) { }
        public override System.Xml.XmlNodeType NodeType { get { throw null; } }
        public string Value { get { throw null; } set { } }
        public override void WriteTo(System.Xml.XmlWriter writer) { }
        public override System.Threading.Tasks.Task WriteToAsync(System.Xml.XmlWriter writer, System.Threading.CancellationToken cancellationToken) { throw null; }
    }
}
namespace System.Xml.Schema
{
    public static partial class Extensions
    {
        public static System.Xml.Schema.IXmlSchemaInfo? GetSchemaInfo(this System.Xml.Linq.XAttribute source) { throw null; }
        public static System.Xml.Schema.IXmlSchemaInfo? GetSchemaInfo(this System.Xml.Linq.XElement source) { throw null; }
        public static void Validate(this System.Xml.Linq.XAttribute source, System.Xml.Schema.XmlSchemaObject partialValidationType, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler) { }
        public static void Validate(this System.Xml.Linq.XAttribute source, System.Xml.Schema.XmlSchemaObject partialValidationType, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler, bool addSchemaInfo) { }
        public static void Validate(this System.Xml.Linq.XDocument source, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler) { }
        public static void Validate(this System.Xml.Linq.XDocument source, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler, bool addSchemaInfo) { }
        public static void Validate(this System.Xml.Linq.XElement source, System.Xml.Schema.XmlSchemaObject partialValidationType, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler) { }
        public static void Validate(this System.Xml.Linq.XElement source, System.Xml.Schema.XmlSchemaObject partialValidationType, System.Xml.Schema.XmlSchemaSet schemas, System.Xml.Schema.ValidationEventHandler? validationEventHandler, bool addSchemaInfo) { }
    }
}
*/