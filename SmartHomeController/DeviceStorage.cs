using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filePath;

        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        public DeviceStorage(string csv_filePath)
        {
            this.filePath = csv_filePath;
        }

        public bool fileExists()
        {
            return File.Exists(filePath);
        }

        public void Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                devices.Add(FromCsv(line));
            }
        }

        private SmartDevice FromCsv(string line)
        {
            string[] parts = line.Split(',');

            //split the line into parts and create a new SmartDevice object based on the type
            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);

            switch (type)
            {
                case "light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on);

            }
        }

    }
}
