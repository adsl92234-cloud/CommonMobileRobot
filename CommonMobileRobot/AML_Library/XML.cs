using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO;
using System.Windows.Forms;
using System.Collections;

namespace AML
{
    class XML
    {  
        /// <summary>載入並保留空白，存檔後註解仍維持在原本設定值的右側</summary>
        private static XmlDocument LoadPreserveLayout(string file)
        {
            XmlDocument doc = new XmlDocument();
            doc.PreserveWhitespace = true;
            doc.Load(file + ".xml");
            return doc;
        }

        /// <summary>新增子節點並補上換行與縮排，格式與其他節點一致</summary>
        private static void AppendChildIndented(XmlNode parent, XmlNode child)
        {
            XmlWhitespace closing = parent.LastChild as XmlWhitespace;
            if (closing == null)
            {
                parent.AppendChild(child);
                return;
            }
            int depth = 0;
            for (XmlNode n = parent; n.ParentNode != null && !(n.ParentNode is XmlDocument); n = n.ParentNode)
                depth++;
            string indent = Environment.NewLine + new string(' ', 2 * (depth + 1));
            parent.InsertBefore(parent.OwnerDocument.CreateWhitespace(indent), closing);
            parent.InsertBefore(child, closing);
        }

        public static void CreateFile(string file)
        {
            XmlDocument DOC = new XmlDocument();
            XmlElement ROOT = DOC.CreateElement(file);
            DOC.AppendChild(ROOT);

            DOC.Save(file+".xml");

        }
        public static void CreateNode(string file, string node, string node1)
        {
            XmlDocument DOC = LoadPreserveLayout(file);

            XmlNode NODE = DOC.SelectSingleNode(node);
            if (NODE == null)
                return;

            XmlElement NODE1 = DOC.CreateElement(node1);
            AppendChildIndented(NODE, NODE1);

            DOC.Save(file+".xml");
        }
        public static void CreateStatement(string file, string node, string title, string statement1, string statement2)
        {
            XmlDocument DOC = LoadPreserveLayout(file);

            XmlNode NODE = DOC.SelectSingleNode(node);
            if (NODE == null)
                return;

            XmlElement STATEMENT = DOC.CreateElement(title);
            STATEMENT.SetAttribute(statement1, statement2);
            AppendChildIndented(NODE, STATEMENT);

            DOC.Save(file+".xml");
        }
        public static string Read(string file , string node ,string defaultValue)
        {
            XmlDocument DOC = new XmlDocument();
            try
            {
                DOC.Load(file + ".xml");
                XmlNode NODE = DOC.SelectSingleNode(node);
                if (NODE == null)
                    throw new Exception();

                XmlElement ELEMENT = (XmlElement)NODE;
                string data = ELEMENT.GetAttribute("value");

                return data;
            }
            catch (Exception ex)
            {
                return defaultValue;
            }
        }
        public static string Read(string node, string defaultValue)
        {
            XmlDocument DOC = new XmlDocument();
            try
            {
                DOC.Load("Setting.xml");
                XmlNode NODE = DOC.SelectSingleNode(node);
                if (NODE == null)
                    throw new Exception();

                XmlElement ELEMENT = (XmlElement)NODE;
                string data = ELEMENT.GetAttribute("value");

                return data;
            }
            catch
            {
                return defaultValue;
            }
        }
        public static void Delete(string file, string node)
        {
            XmlDocument DOC = LoadPreserveLayout(file);

            XmlNode NODE = DOC.SelectSingleNode(node);
            if (NODE == null)
                return;

            XmlElement DELETE = (XmlElement) NODE;
            DELETE.RemoveAll();

            DOC.Save(file+".xml");
        }

        // test
        public static void ReWrite(string file, string node, string target, string statement)
        {
            XmlDocument DOC = LoadPreserveLayout(file);

            XmlNode NODE = DOC.SelectSingleNode(node);
            if (NODE == null)
                return;

            XmlElement ELEMENT = (XmlElement)NODE;
            string data = ELEMENT.GetAttribute(target);
            XmlAttribute attribute = ELEMENT.GetAttributeNode(target);
            XmlAttributeCollection attributes = ELEMENT.Attributes;

            string space = "";

            foreach(XmlAttribute item in attributes)
            {
                space += item.Name + "," + item.Value + Environment.NewLine;
                if (item.Name == target)
                    item.Value = statement;

            }

            DOC.Save(file+".xml");
}
        public static string[] GetAllNodes(string file)
        {
            try
            {
                //Create the XmlDocument.
                List<string> lstlevel = new List<string>();
                XmlDocument document = new XmlDocument();
                document.Load(file + ".xml");
                foreach (XmlNode node in document.GetElementsByTagName("Setting"))
                {
                    foreach (XmlNode node1 in node.ChildNodes)
                    {
                        foreach (XmlNode node2 in node1.ChildNodes)
                        {
                            lstlevel.Add(node1.Name + "," + node2.Name);
                        }
                    }
                }
                return lstlevel.ToArray();
            }
            catch
            {
                return null;
            }
        }
 public static void UpdataNodeValue(string file,string node,string value)
        {
            XmlDocument DOC = LoadPreserveLayout(file);

            XmlNode NODE = DOC.SelectSingleNode(node);
            if (NODE == null)
                return;

            XmlElement ELEMENT = (XmlElement)NODE;
            ELEMENT.SetAttribute("value", value);
            DOC.Save(file + ".xml");
        }
    }
}
