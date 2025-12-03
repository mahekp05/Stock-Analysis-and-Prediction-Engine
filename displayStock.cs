///Name: Mahek Patel
///U10206053
///
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project_3
{
    public partial class displayStock : Form
    {
        // List of all candlesticks read from file
        private List<Candlestick> candlestick = null;

        // Binding list of candlesticks bound to DataGridView 
        private BindingList<Candlestick> boundCandlesticks = null;

        // Variable to store starting date
        private DateTime startDate = new DateTime(2000, 1, 1);

        // Variable to store ending date
        private DateTime endDate = DateTime.Now;

        /// <summary>
        /// Default constructor for the Form. 
        /// Initializes UI components, candlestick data structures, bindings, and preset date values.
        /// </summary>
        public displayStock()
        {
            InitializeComponent(); // Initialize form components.

            candlestick = new List<Candlestick>(); // Initialize the list of candlesticks.

            boundCandlesticks = new BindingList<Candlestick>(); // Initialize the BindingList for dynamic updates.

            candlestickBindingSource.DataSource = boundCandlesticks; // Bind the BindingList to the BindingSource.

            BindData(); // Bind the candlestick data to the chart.

            // Set the date pickers to the specified start and end dates.
            dateTimePicker_startDate.Value = startDate;
            dateTimePicker_endDate.Value = endDate;
        }

        /// <summary>
        /// Overloaded constructor for creating child forms.
        /// Loads candlestick data from a specified file and processes it.
        /// </summary>
        /// <param name="stockPath">Path to the stock data file.</param>
        /// <param name="start">Start date passed from the parent form.</param>
        /// <param name="end">End date passed from the parent form.</param>
        public displayStock(string stockPath, DateTime start, DateTime end)
        {
            InitializeComponent(); // Initialize form components.

            candlestick = new List<Candlestick>(); // Initialize the list of candlesticks.

            boundCandlesticks = new BindingList<Candlestick>(); // Initialize the BindingList for dynamic updates.

            candlestickBindingSource.DataSource = boundCandlesticks; // Bind the BindingList to the BindingSource.

            BindData(); // Bind the candlestick data to the chart.

            // Set the date pickers based on the parent form's date range.
            dateTimePicker_startDate.Value = startDate = start;
            dateTimePicker_endDate.Value = endDate = end;

            candlestick = readFile(stockPath); // Read and load candlestick data from the specified file.

            MessageBox.Show($"Candlesticks loaded: {candlestick.Count}"); // Display the number of loaded candlesticks.

            filterList(); // Filter the candlestick list based on the date range.

            detectPeakandValley(); // Detect peaks and valleys in the candlestick data.

            displayCandlesticks(); // Update the chart and DataGridView with filtered data.
        }

        /// <summary>
        /// Event handler for the "Open File" button. 
        /// Displays the file explorer for selecting stock data files.
        /// </summary>
        /// <param name="sender">Event source object.</param>
        /// <param name="e">Event arguments.</param>
        private void Button_openFile_Click(object sender, EventArgs e)
        {
            Text = "Opening File..."; // Update the form's title to indicate file opening.
            openFileDialog_stockPick.ShowDialog(); // Display the file explorer for file selection.
        }

        /// <summary>
        /// Event handler for the "Update" button. 
        /// Filters and updates the displayed candlestick data based on the selected date range.
        /// </summary>
        /// <param name="sender">Event source object.</param>
        /// <param name="e">Event arguments.</param>
        private void button_Update_Click(object sender, EventArgs e)
        {
            DateTime startDate = dateTimePicker_startDate.Value; // Get the selected start date.
            DateTime endDate = dateTimePicker_endDate.Value;     // Get the selected end date.

            updateComboBox(); // Update the ComboBox with pattern options.

            // Filter the candlestick list based on the selected date range.
            var filterCandlesticks = filterList(candlestick, startDate, endDate);

            // Update the BindingList with the filtered candlestick data.
            boundCandlesticks = new BindingList<Candlestick>(filterCandlesticks);
            candlestickBindingSource.DataSource = boundCandlesticks;

            BindData(); // Re-bind the filtered data to the chart.

            normalizeChart(); // Normalize the chart axes for the filtered data.

            displayCandlesticks(); // Refresh chart annotations and UI.
        }

        /// <summary>
        /// Event handler for the file dialog's "OK" event. 
        /// Reads and processes candlestick data from the selected files.
        /// </summary>
        /// <param name="sender">Event source object.</param>
        /// <param name="e">Event arguments containing file dialog results.</param>
        private void openFileDialog_stockPick_FileOk(object sender, CancelEventArgs e)
        {
            int n = openFileDialog_stockPick.FileNames.Count(); // Count the number of files selected.

            // If files are loaded into the parent form, clear existing data.
            if (n > 0)
            {
                candlestick.Clear();       // Clear the current candlestick list.
                boundCandlesticks.Clear(); // Clear the BindingList.
            }

            // Process each selected file.
            for (int i = 0; i < n; ++i)
            {
                string pathName = openFileDialog_stockPick.FileNames[i]; // Get the file path.
                string ticker = Path.GetFileNameWithoutExtension(pathName); // Extract the ticker name.

                displayStock form_StockViewer; // Reference for stock display form.

                if (i == 0) // If this is the first file, treat it as the parent.
                {
                    form_StockViewer = this; // Use the current form as the parent.
                    form_StockViewer.Text = "Parent: " + ticker;
                    form_StockViewer.candlestick = readFile(pathName); // Read the file.
                }
                else // For additional files, create child forms.
                {
                    form_StockViewer = new displayStock(pathName, startDate, endDate); // Instantiate child form.
                    form_StockViewer.Text = "Child: " + ticker;
                }

                form_StockViewer.Show(); // Show the form.
                form_StockViewer.BringToFront(); // Bring it to the front.
            }

            boundCandlesticks = new BindingList<Candlestick>(candlestick); // Update the BindingList.
            BindData(); // Re-bind the data to the chart and DataGridView.

            normalizeChart(); // Normalize the chart axes.

            detectPeakandValley(); // Detect peaks and valleys in the candlestick data.

            displayCandlesticks(); // Refresh chart annotations and UI.
        }


        /// <summary>
        /// Detects peaks and valleys in the candlestick data and updates the respective flags.
        /// </summary>
        private void detectPeakandValley()
        {
            for (int i = 1; i < candlestick.Count - 1; i++)
            {
                var current = (smartCandlestick)candlestick[i];
                var previous = (smartCandlestick)candlestick[i - 1];
                var next = (smartCandlestick)candlestick[i + 1];

                // Detect a Peak (current high is greater than previous and next high)
                if (current.High > previous.High && current.High > next.High)
                {
                    current.isPeak = true;
                }

                // Detect a Valley (current low is lower than previous and next low)
                if (current.Low < previous.Low && current.Low < next.Low)
                {
                    current.isValley = true;
                }
            }
        }





        /// <summary>
        /// Method that reads csv data from passed file, store in candlestick list, then return list
        /// </summary>
        /// <param name="filename">"Name of the file"</param>
        /// <returns></returns>
        private List<Candlestick> readFile(string filename)
        {
            const string referenceString = "Date,Open,High,Low,Close,Volume";
            List<Candlestick> list = new List<Candlestick>();
            using (StreamReader sr = new StreamReader(filename))
            {
                string line = sr.ReadLine();
                if (line == referenceString)
                {
                    while ((line = sr.ReadLine()) != null)
                    {
                        try
                        {
                            var cs = new smartCandlestick(line); // Ensure casting to smartCandlestick
                            if (cs.IsValid())
                                list.Add(cs);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error parsing line: {line}\n{ex.Message}", "Parsing Error");
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Overload of goReadFile
        /// </summary>
        private void goReadFile()
        {
            //Go read data from file into candlesticks list
            candlestick = readFile(openFileDialog_stockPick.FileName);
            MessageBox.Show($"Candlesticks loaded: {candlestick.Count}");
            //Bind list to binding list
            boundCandlesticks = new BindingList<Candlestick>(candlestick);
        }

        /// <summary>
        /// Method that parses through candlesticks,
        /// Add candlesticks within date range from candlestick list into new list,
        /// Return filtered list
        /// </summary>
        /// <param name="list">"Candlesticks list containing all data"</param>
        /// <returns></returns>
        private List<Candlestick> filterList(List<Candlestick> list, DateTime start, DateTime end)
        {
            List<Candlestick> filter = new List<Candlestick>();
            // Iterate through each candlestick in list
            foreach (Candlestick cs in list)
            {
                // Check if date is inclusively within range and store in filtered list
                if (cs != null && cs.Date >= start && cs.Date <= end)
                {
                    filter.Add(cs);
                }
            }
            return filter;
        }

        /// <summary>
        /// Filters candlesticks based on a specified date range.
        /// </summary>
        /// <param name="list">The list of candlesticks to filter.</param>
        /// <param name="start">The start date of the range.</param>
        /// <param name="end">The end date of the range.</param>
        /// <returns>A list of candlesticks within the specified date range.</returns>
        private void filterList()
        {
            // Go filter the candlesticks list and place in temp variable called filter
            List<Candlestick> filterCandlesticks = filterList(candlestick, startDate, endDate);
            MessageBox.Show($"Filtered candlesticks: {filterCandlesticks.Count}");

            // Update boundCandlesticks
            boundCandlesticks = new BindingList<Candlestick>(filterCandlesticks);
            candlestickBindingSource.DataSource = boundCandlesticks;

            // Re-bind the chart
            BindData();

            // Normalize the chart
            normalizeChart();

            // Update chart annotations
            displayCandlesticks();

            // Update Combo Box
            updateComboBox();
        }


        /// <summary>
        /// Method that displays the data to a chart after normalizing the Y axis
        /// </summary>
        /// <param name="bindList">"Binding list containing the data that needs to be displayed"</param>
        private void displayCandlesticks(BindingList<Candlestick> bindList)
        {
            // Normalize the chart and clear previous annotations
            normalizeChart();
            chart_OHLCV.Annotations.Clear();


            chart_OHLCV.Series["Series_OHLC"].XValueType = ChartValueType.DateTime;
            chart_OHLCV.Series["Series_OHLC"].XValueMember = "Date";
            chart_OHLCV.Series["Series_OHLC"].YValueMembers = "High,Low,Open,Close";
            chart_OHLCV.Series["Series_OHLC"].ChartType = SeriesChartType.Candlestick;
            chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisX.LabelStyle.Format = "yyyy-MM-dd";
            chart_OHLCV.Series["Series_OHLC"].IsXValueIndexed = false; // Ensures proper alignment

            // Re-detect peaks and valleys for the filtered candlesticks
            detectPeakandValley();

            // Detect peaks and valleys, adding annotations and lines for each
            identifyPeakandValue(bindList);

            // Normalize the chart to reflect updated values
            normalizeChart();



        }



        /// <summary>
        /// Identifies peaks and valleys in the candlestick data and updates the respective flags.
        /// </summary>
        private void identifyPeakandValue(BindingList<Candlestick> filteredCandlesticks)
        {
            for (int i = 1; i < filteredCandlesticks.Count - 1; i++)
            {
                var current = filteredCandlesticks[i];
                var previous = filteredCandlesticks[i - 1];
                var next = filteredCandlesticks[i + 1];

                // Check for Peak
                if (current.High > previous.High && current.High > next.High)
                {
                    addTextAnnotation(chart_OHLCV, "Peak", current.High, i, Color.Green);
                    AddHorizontalLine(current.High, Color.Green);
                }
                // Check for Valley
                else if (current.Low < previous.Low && current.Low < next.Low)
                {
                    addTextAnnotation(chart_OHLCV, "Valley", current.Low, i, Color.Red);
                    AddHorizontalLine(current.Low, Color.Red);
                }
            }
        }

        /// <summary>
        /// Adds text annotation to peak and valley
        /// </summary>
        private void addTextAnnotation(Chart chart, string text, decimal price, int index, Color color)
        {
            var newAnnotation = new TextAnnotation
            {
                Text = text,
                ForeColor = color,
                Font = new Font("Arial", 8),
                TextStyle = TextStyle.Frame,
                Alignment = ContentAlignment.TopCenter,
                AxisX = chart.ChartAreas["ChartArea_OHLC"].AxisX,
                AxisY = chart.ChartAreas["ChartArea_OHLC"].AxisY,
                AnchorX = index + 1,
                AnchorY = (double)price,
            };
            chart.Annotations.Add(newAnnotation);
        }

        /// <summary>
        /// adds red and green horizontal lines
        /// </summary>
        private void AddHorizontalLine(decimal yValue, Color color)
        {
            var lineAnnotation = new HorizontalLineAnnotation
            {
                AxisX = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisX,
                AxisY = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY,
                LineColor = color,
                LineWidth = 2,
                IsInfinitive = true,
                ClipToChartArea = "ChartArea_OHLC",
                AnchorY = (double)yValue
            };
            chart_OHLCV.Annotations.Add(lineAnnotation);
        }



        /// <summary>
        /// Overload of displayCandlesticks
        /// </summary>
        private void displayCandlesticks()
        {
            //Go set the data source of grid and chart to binding list and normalize chart
            displayCandlesticks(boundCandlesticks);
        }

        /// <summary>
        /// Normalizes the chart by finding the lowest and highest value in total data
        /// Sets the Y axis to 2% more and less than the highest and lowest value respectively
        /// </summary>
        /// <param name="bindList">"Binding list containing the data that needs to be displayed"</param>
        private void normalizeChart(BindingList<Candlestick> bindList)
        {
            // Check if the list is empty to avoid errors
            if (bindList == null || bindList.Count == 0)
                return;

            // Initialize min and max based on the first candlestick in the list
            decimal min = bindList[0].Low;
            decimal max = bindList[0].High;

            // Iterate through each candlestick to find the actual min and max values
            foreach (Candlestick c in bindList)
            {
                if (c.Low < min) min = c.Low;
                if (c.High > max) max = c.High;
            }

            // Apply a 2% margin above and below the min and max values for better visualization
            double axisMin = Math.Floor((double)min * 0.98);
            double axisMax = Math.Ceiling((double)max * 1.02);

            // Set the Y-axis minimum and maximum
            chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY.Minimum = (double)axisMin;
            chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY.Maximum = (double)axisMax;
        }


        /// <summary>
        /// Overload of normalizeChart
        /// </summary>
        private void normalizeChart()
        {
            //Go find the minimum and maximum low and high values from all of the candlesticks
            normalizeChart(boundCandlesticks);
        }

        /// <summary>
        /// Updates the items in the comboBox_Patterns based on the specified binding list of Candlestick objects.
        /// </summary>
        /// <param name="bindList">The binding list of Candlestick objects to update the combo box with.</param>
        private void updateComboBox(BindingList<Candlestick> bindList)
        {
            // Check if the binding list is not empty.
            if (bindList.Count != 0)
            {
                // Clear existing items in the comboBox_Patterns.
                comboBox_Patterns.Items.Clear();

                // Get the first SmartCandlestick object from the binding list.
                smartCandlestick scs = (smartCandlestick)bindList[0];

                // Iterate through each key in the SmartCandlestick's pattern dictionary.
                foreach (string key in scs.Dictionary_Pattern.Keys)
                {
                    // Add the key (pattern name) to the comboBox_Patterns.
                    comboBox_Patterns.Items.Add(key);
                }
            }
        }


        /// <summary>
        /// Overload of updateComboBox
        /// </summary>
        private void updateComboBox()
        {
            updateComboBox(boundCandlesticks);
        }

        /// <summary>
        /// Reads the data from the file, filters the list by dates, and displays data to chart
        /// </summary>
        private void readAndDisplayStock()
        {
            // Read file
            goReadFile();

            // Filter list
            filterList();

            // Detect peaks and valleys
            detectPeakandValley();

            // Bind data to the chart
            BindData();

            // Normalize the chart
            normalizeChart();

            // Display data annotations
            displayCandlesticks();

            // Initialize scrollbars
            InitializeScrollBars();
        }

        /// <summary>
        /// Date time picker event to update starting date when value of picker changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dateTimePicker_startDate_ValueChanged(object sender, EventArgs e)
        {
            //Store starting date
            startDate = dateTimePicker_startDate.Value;
            UpdateChart();
        }

        /// <summary>
        /// Date time picker event to update ending date when value of picker changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dateTimePicker_endDate_ValueChanged(object sender, EventArgs e)
        {
            //Store ending date
            endDate = dateTimePicker_endDate.Value;
            UpdateChart();
        }

        /// <summary>
        /// Updates the chart based on the current filtered candlestick data and date range.
        /// This method refreshes the data bindings, normalizes the chart axes, and adds annotations for peaks and valleys.
        /// </summary>
        private void UpdateChart()
        {
            // Filter the candlestick data using the selected start and end dates.
            List<Candlestick> filterCandlesticks = filterList(candlestick, startDate, endDate);

            // Update the BindingList with the filtered candlesticks for dynamic updates.
            boundCandlesticks = new BindingList<Candlestick>(filterCandlesticks);
            candlestickBindingSource.DataSource = boundCandlesticks; // Bind the updated data source.

            BindData(); // Re-bind the filtered candlestick data to the chart.

            normalizeChart(); // Normalize the chart axes to fit the filtered data.

            detectPeakandValley(); // Detect and flag peaks and valleys in the filtered candlestick data.

            displayCandlesticks(); // Update the chart with annotations for peaks and valleys.
        }



        /// <summary>
        /// Event handler for the Form Load event.
        /// This method is triggered when the form is loaded into memory.
        /// </summary>
        /// <param name="sender">The object that raised the event (typically the form).</param>
        /// <param name="e">Event arguments containing additional information about the event.</param>
        private void Form_Project_2_Load(object sender, EventArgs e)
        {
            // This method is currently empty but serves as a placeholder for any initialization logic
            // that needs to occur when the form is first loaded.
            //
            // Example:
            // - Set default values for UI elements.
            // - Load initial data.
            // - Configure event handlers dynamically.
        }

        /// <summary>
        /// Event handler for the comboBox_Patterns_SelectedIndexChanged event.
        /// This method updates the chart by adding annotations for candlesticks 
        /// that match the selected pattern in the ComboBox.
        /// </summary>
        /// <param name="sender">The object that triggered the event (ComboBox).</param>
        /// <param name="e">Event arguments providing details about the event.</param>
        private void comboBox_Patterns_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear any existing annotations on the chart.
            chart_OHLCV.Annotations.Clear();

            // Iterate through each bound candlestick in the list.
            for (int i = 0; i < boundCandlesticks.Count; i++)
            {
                // Retrieve the SmartCandlestick object at the current index.
                smartCandlestick scs = (smartCandlestick)boundCandlesticks[i];

                // Retrieve the data point at the current index from the chart's series.
                DataPoint dataPoint = chart_OHLCV.Series[0].Points[i];

                // Check if the SmartCandlestick object is not null.
                if (scs != null)
                {
                    // Create a new ArrowAnnotation object.
                    ArrowAnnotation arrow = new ArrowAnnotation();

                    // Set the X and Y axes for the arrow annotation.
                    arrow.AxisX = chart_OHLCV.ChartAreas[0].AxisX;
                    arrow.AxisY = chart_OHLCV.ChartAreas[0].AxisY;

                    // Set the width and height of the arrow.
                    arrow.Width = 1.0;
                    arrow.Height = 4.0;

                    // Check if the selected pattern exists in the SmartCandlestick's pattern dictionary.
                    if (scs.Dictionary_Pattern[comboBox_Patterns.SelectedItem.ToString()])
                    {
                        // Set the data point as the anchor point for the arrow annotation.
                        arrow.SetAnchor(dataPoint);

                        // Add the arrow annotation to the chart's annotations collection.
                        chart_OHLCV.Annotations.Add(arrow);
                    }
                }
            }
        }


        private Point? dragStartPoint = null;
        private Rectangle dragRectangle = Rectangle.Empty;

        /// <summary>
        /// Event handler for the MouseDown event on the chart.
        /// Initializes a drag operation if the left mouse button is pressed within the valid chart area.
        /// </summary>
        /// <param name="sender">The chart control that triggered the event.</param>
        /// <param name="e">Mouse event arguments providing details about the mouse position and button pressed.</param>
        private void chart_OHLCV_MouseDown(object sender, MouseEventArgs e)
        {
            // Check if the left mouse button is pressed.
            if (e.Button == MouseButtons.Left)
            {
                // Perform a HitTest to determine if the mouse click occurred in a valid chart area.
                HitTestResult hitResult = chart_OHLCV.HitTest(e.X, e.Y);

                // Ensure the mouse click occurred within the "ChartArea_OHLC" chart area.
                if (hitResult.ChartArea != null && hitResult.ChartArea.Name == "ChartArea_OHLC")
                {
                    // Record the starting point of the drag operation.
                    dragStartPoint = e.Location;

                    // Reset the drag rectangle.
                    dragRectangle = Rectangle.Empty;

                    // Redraw the chart to ensure any updates are reflected visually.
                    chart_OHLCV.Invalidate();
                }
                else
                {
                    // Notify the user if the selection started outside the valid chart area.
                    MessageBox.Show("Please start your selection within the candlestick chart area.", "Invalid Selection");
                }
            }
        }



        /// <summary>
        /// Event handler for the MouseMove event on the chart.
        /// Updates the drag rectangle as the mouse moves while the left button is held down.
        /// </summary>
        /// <param name="sender">The chart control that triggered the event.</param>
        /// <param name="e">Mouse event arguments providing details about the mouse position and buttons pressed.</param>
        private void chart_OHLCV_MouseMove(object sender, MouseEventArgs e)
        {
            // Check if a drag operation is in progress (dragStartPoint is set) and the left mouse button is pressed.
            if (dragStartPoint.HasValue && e.Button == MouseButtons.Left)
            {
                var endPoint = e.Location; // Get the current mouse location as the end point of the drag.

                var chartArea = chart_OHLCV.ChartAreas["ChartArea_OHLC"]; // Reference the chart area being interacted with.

                // Calculate the plot area rectangle of the chart area relative to the chart's size.
                var plotArea = chartArea.Position.ToRectangle(chart_OHLCV.Size);

                // Compute the drag rectangle by clamping it to the plot area.
                dragRectangle = Rectangle.Intersect(
                    new Rectangle(
                        Math.Min(dragStartPoint.Value.X, endPoint.X), // Calculate left boundary.
                        Math.Min(dragStartPoint.Value.Y, endPoint.Y), // Calculate top boundary.
                        Math.Abs(dragStartPoint.Value.X - endPoint.X), // Calculate width.
                        Math.Abs(dragStartPoint.Value.Y - endPoint.Y)  // Calculate height.
                    ),
                    plotArea // Ensure the rectangle does not extend outside the plot area.
                );

                chart_OHLCV.Invalidate(); // Redraw the chart to show the updated drag rectangle.
            }
        }



        /// <summary>
        /// Event handler for the MouseUp event on the chart.
        /// Finalizes the drag operation, processes the selected range, and resets the drag state.
        /// </summary>
        /// <param name="sender">The chart control that triggered the event.</param>
        /// <param name="e">Mouse event arguments providing details about the mouse position and buttons pressed.</param>
        private void chart_OHLCV_MouseUp(object sender, MouseEventArgs e)
        {
            // Perform a HitTest to verify if the mouse release occurred within a valid chart area.
            HitTestResult hitResult = chart_OHLCV.HitTest(e.X, e.Y);

            // Check if the drag operation was initiated (dragStartPoint is set).
            if (dragStartPoint.HasValue)
            {
                var chartArea = chart_OHLCV.ChartAreas["ChartArea_OHLC"]; // Reference the chart area being interacted with.

                // Convert the drag rectangle's pixel positions to X-axis values.
                double xStart = chartArea.AxisX.PixelPositionToValue(dragRectangle.Left);  // Start of the drag range.
                double xEnd = chartArea.AxisX.PixelPositionToValue(dragRectangle.Right);  // End of the drag range.

                // Find the closest candlestick indices for the selected X-axis range.
                startWaveIndex = FindClosestIndex(xStart);
                endWaveIndex = FindClosestIndex(xEnd);

                // Validate and process the wave defined by the selected candlesticks.
                ValidateAndProcessWave();

                // Reset the drag state and redraw the chart.
                ResetDragSelection();
            }
        }





        /// <summary>
        /// Finds the closest index in the candlestick list based on the given X-axis value.
        /// </summary>
        /// <param name="xValue">The X-axis value (as a double) to locate in the candlestick data.</param>
        /// <returns>
        /// The index of the first candlestick whose date (converted to OLE Automation date) 
        /// is greater than or equal to the specified X-axis value. 
        /// If no such candlestick is found, returns the last index in the list.
        /// </returns>
        private int FindClosestIndex(double xValue)
        {
            // Iterate through the list of candlesticks.
            for (int i = 0; i < boundCandlesticks.Count; i++)
            {
                // Compare the OLE Automation date of the candlestick with the given X-axis value.
                if (boundCandlesticks[i].Date.ToOADate() >= xValue)
                {
                    return i; // Return the current index if the condition is met.
                }
            }

            // If no candlestick satisfies the condition, return the last index in the list.
            return boundCandlesticks.Count - 1;
        }



        /// <summary>
        /// Resets the drag selection state by clearing the starting point and drag rectangle.
        /// Triggers a chart redraw to ensure visual updates are reflected.
        /// </summary>
        private void ResetDragSelection()
        {
            dragStartPoint = null; // Clear the starting point of the drag operation.
            dragRectangle = Rectangle.Empty; // Reset the drag rectangle to an empty state.
            chart_OHLCV.Invalidate(); // Redraw the chart to clear the drag visualization.
        }

        /// <summary>
        /// Event handler for the Paint event on the chart.
        /// Handles the rendering of the drag rectangle when the chart is being redrawn.
        /// </summary>
        /// <param name="sender">The chart control triggering the event.</param>
        /// <param name="e">Paint event arguments providing access to graphics for rendering.</param>
        private void chart_OHLCV_Paint(object sender, PaintEventArgs e)
        {
            // Check if there is a valid drag rectangle to render.
            if (dragRectangle != Rectangle.Empty)
            {
                // Draw the rectangle border using a blue pen.
                using (var pen = new Pen(Color.Blue, 2)) // Set border color and width.
                {
                    e.Graphics.DrawRectangle(pen, dragRectangle); // Render the rectangle's border.
                }

                // Fill the rectangle with a semi-transparent blue color for visualization.
                using (var brush = new SolidBrush(Color.FromArgb(50, Color.Blue)))
                {
                    e.Graphics.FillRectangle(brush, dragRectangle); // Render the filled rectangle.
                }
            }
        }

        /// <summary>
        /// Initializes the start and end scrollbars based on the number of candlesticks.
        /// Sets their minimum, maximum, and default values to match the candlestick data range.
        /// </summary>
        private void InitializeScrollBars()
        {
            // Ensure the candlestick list is not null and contains data.
            if (boundCandlesticks != null && boundCandlesticks.Count > 0)
            {
                // Configure the starting scrollbar.
                hScrollBar_Start.Minimum = 0; // Set the minimum value to the first index.
                hScrollBar_Start.Maximum = boundCandlesticks.Count - 1; // Set the maximum to the last index.
                hScrollBar_Start.Value = 0; // Default to the first candlestick.

                // Configure the ending scrollbar.
                hScrollBar_End.Minimum = 0; // Set the minimum value to the first index.
                hScrollBar_End.Maximum = boundCandlesticks.Count - 1; // Set the maximum to the last index.
                hScrollBar_End.Value = boundCandlesticks.Count - 1; // Default to the last candlestick.
            }
        }



        private int startWaveIndex = -1;
        private int endWaveIndex = -1;

        /// <summary>
        /// Event handler for the MouseClick event on the chart.
        /// Allows users to select start and end points of a wave by clicking on data points in the chart.
        /// </summary>
        /// <param name="sender">The chart control triggering the event.</param>
        /// <param name="e">Mouse event arguments providing details about the mouse position and button pressed.</param>
        private void chart_OHLCV_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                // Perform a HitTest to determine if the mouse click is on a chart element.
                HitTestResult result = chart_OHLCV.HitTest(e.X, e.Y);

                // Check if the clicked element is a data point on the chart.
                if (result.ChartElementType == ChartElementType.DataPoint)
                {
                    int selectedIndex = result.PointIndex; // Retrieve the index of the selected data point.

                    // If no start point is set, assign the selected index as the start of the wave.
                    if (startWaveIndex == -1)
                    {
                        startWaveIndex = selectedIndex; // Set the start wave index.
                        MessageBox.Show($"Start of wave selected at index {startWaveIndex}.", "Wave Selection");
                    }
                    // If no end point is set, assign the selected index as the end of the wave.
                    else if (endWaveIndex == -1)
                    {
                        endWaveIndex = selectedIndex; // Set the end wave index.
                        MessageBox.Show($"End of wave selected at index {endWaveIndex}.", "Wave Selection");

                        // Validate the selected wave and process any associated details.
                        ValidateAndProcessWave();
                    }
                }
            }
            catch (Exception ex)
            {
                // Display an error message if something goes wrong during wave selection.
                MessageBox.Show($"Error selecting wave: {ex.Message}", "Error");
            }
        }


        private Dictionary<string, List<decimal>> storedFibonacciLevels = new Dictionary<string, List<decimal>>();

        /// <summary>
        /// Validates the selected wave based on the start and end indices.
        /// Processes the wave by calculating Fibonacci levels, computing beauty metrics,
        /// and displaying results on the chart.
        /// </summary>
        private void ValidateAndProcessWave()
        {
            // Ensure the start and end indices are valid (startWaveIndex is set and endWaveIndex is greater than startWaveIndex).
            if (startWaveIndex >= 0 && endWaveIndex > startWaveIndex)
            {
                // Extract the candlesticks within the selected range.
                var waveCandlesticks = boundCandlesticks
                    .Skip(startWaveIndex)
                    .Take(endWaveIndex - startWaveIndex + 1)
                    .ToList();

                // Retrieve the candlesticks at the start and end indices.
                var start = boundCandlesticks[startWaveIndex];
                var end = boundCandlesticks[endWaveIndex];

                // Validate that the starting candlestick is a peak or valley.
                if (!(start is smartCandlestick sStart && (sStart.isPeak || sStart.isValley)))
                {
                    MessageBox.Show("Invalid wave: The first candlestick must be a peak or valley.", "Invalid Wave");
                    return;
                }

                // Step 1: Calculate Fibonacci levels based on the start high and end low values.
                var fibonacciLevels = CalculateFibonacciLevels(sStart.High, end.Low);

                // Step 2: Display Fibonacci levels as annotations on the chart.
                DisplayFibonacciLevelsInsideRectangle(fibonacciLevels, startWaveIndex, endWaveIndex);

                // Update the numeric input range (e.g., for user-defined price inputs) using the start high and end low.
                UpdateNumericUpDownRange(end.Low, sStart.High);

                // Step 3: Compute and display beauty markers for the candlesticks in the wave.
                ComputeAndDisplayBeautyWithMarkers(fibonacciLevels, startWaveIndex, endWaveIndex);

                // Step 4: Compute the overall beauty of the wave using the Fibonacci levels.
                decimal leewayPercentage = 5m; // ±5% leeway for Fibonacci confirmations.
                int overallBeauty = ComputeOverallWaveBeauty(waveCandlesticks, fibonacciLevels, leewayPercentage);

                // Step 5: Compute beauty as a function of price over the wave's price range.
                var beautyVsPrice = ComputeBeautyAtPrices(waveCandlesticks, end.Low, sStart.High, fibonacciLevels, leewayPercentage);

                // Generate a chart displaying beauty as a function of price.
                GenerateBeautyVsPriceChart(waveCandlesticks, end.Low, sStart.High, fibonacciLevels, leewayPercentage);

                // Step 6: Dynamically compute beauty for a user-defined price.
                decimal targetPrice = GetUserDefinedPrice(end.Low, sStart.High); // Calculate the midpoint or retrieve user input.
                decimal beautyForTargetPrice = ComputeOverallWaveBeautyForPrice(waveCandlesticks, targetPrice, leewayPercentage);

                // Step 7: (Optional) Display results to the user, including overall beauty and beauty at the target price.
                //MessageBox.Show($"Overall Beauty of the wave: {overallBeauty}\n" +
                //                $"Beauty for ${targetPrice}: {beautyForTargetPrice}", "Wave Beauty");
            }
            else
            {
                // Show an error message if the start and end indices are invalid.
                MessageBox.Show("Invalid wave: Ensure the start and end indices are valid.", "Invalid Wave");
            }
        }


        /// <summary>
        /// Dynamically determines a target price for computing beauty metrics.
        /// By default, returns the midpoint between the low and high prices.
        /// </summary>
        /// <param name="low">The lowest price of the selected wave.</param>
        /// <param name="high">The highest price of the selected wave.</param>
        /// <returns>The midpoint between the low and high prices.</returns>
        private decimal GetUserDefinedPrice(decimal low, decimal high)
        {
            // Return the midpoint between the low and high values as the default target price.
            return (low + high) / 2m;
        }




        /// <summary>
        /// Displays Fibonacci levels as annotations inside the selected wave's rectangle on the chart.
        /// </summary>
        /// <param name="fibonacciLevels">A list of decimal values representing the Fibonacci levels to display.</param>
        /// <param name="startIndex">The starting candlestick index of the selected wave.</param>
        /// <param name="endIndex">The ending candlestick index of the selected wave.</param>
        private void DisplayFibonacciLevelsInsideRectangle(List<decimal> fibonacciLevels, int startIndex, int endIndex)
        {
            // Get the chart area where the Fibonacci levels will be displayed.
            var chartArea = chart_OHLCV.ChartAreas["ChartArea_OHLC"];

            // Convert the start and end candlestick dates to X-axis values (OLE Automation dates).
            double xStart = boundCandlesticks[startIndex].Date.ToOADate(); // Start X-axis value.
            double xEnd = boundCandlesticks[endIndex].Date.ToOADate();     // End X-axis value.

            // Calculate the midpoint of the wave for positioning the annotations.
            double midX = (xStart + xEnd) / 2;

            // Iterate through each Fibonacci level and create an annotation for it.
            foreach (var level in fibonacciLevels)
            {
                // Create a text annotation for the Fibonacci level.
                var textAnnotation = new TextAnnotation
                {
                    Text = $"{level:F2}", // Format the Fibonacci value as a string with 2 decimal places.
                    ForeColor = Color.Gray, // Set the color of the annotation text to gray.
                    Font = new Font("Arial", 8), // Set the font to Arial with size 8.
                    AxisX = chartArea.AxisX, // Associate the annotation with the X-axis of the chart area.
                    AxisY = chartArea.AxisY, // Associate the annotation with the Y-axis of the chart area.

                    // Position the annotation at the midpoint, clamped within the wave bounds.
                    AnchorX = midX < xStart ? xStart : (midX > xEnd ? xEnd : midX),
                    AnchorY = (double)level, // Align the annotation with the Fibonacci level on the Y-axis.
                    Alignment = ContentAlignment.MiddleCenter // Center the text alignment.
                };

                // Add the annotation to the chart.
                chart_OHLCV.Annotations.Add(textAnnotation);
            }
        }



        /// <summary>
        /// Binds the candlestick data to the chart and configures its properties.
        /// Ensures the data is properly visualized on the candlestick chart.
        /// </summary>
        private void BindData()
        {
            try
            {
                // Set the data source for the binding source to the bound candlesticks.
                candlestickBindingSource.DataSource = boundCandlesticks;

                // Bind the chart's data source to the candlestick binding source.
                chart_OHLCV.DataSource = candlestickBindingSource;

                // Trigger data binding to reflect the changes in the chart.
                chart_OHLCV.DataBind();

                // Configure the candlestick series after data binding.
                chart_OHLCV.Series["Series_OHLC"].XValueType = ChartValueType.DateTime; // Set X-axis as DateTime.
                chart_OHLCV.Series["Series_OHLC"].XValueMember = "Date"; // Map the X-axis values to the "Date" property.
                chart_OHLCV.Series["Series_OHLC"].YValueMembers = "High,Low,Open,Close"; // Map the Y-axis to these properties.
                chart_OHLCV.Series["Series_OHLC"].ChartType = SeriesChartType.Candlestick; // Set the chart type as Candlestick.
                chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisX.LabelStyle.Format = "yyyy-MM-dd"; // Format X-axis labels as dates.
                chart_OHLCV.Series["Series_OHLC"].IsXValueIndexed = false; // Ensure proper alignment of the X-axis values.

                // Validate if the candlestick list is empty after binding.
                if (boundCandlesticks == null || boundCandlesticks.Count == 0)
                {
                    // Uncomment this if you want to notify users about empty data.
                    // MessageBox.Show("No data available to display.", "Data Binding Issue");
                    return;
                }

                // Optional: Validate each candlestick to ensure data integrity.
                foreach (var cs in boundCandlesticks)
                {
                    if (!cs.IsValid()) // Check if the candlestick data is valid.
                    {
                        MessageBox.Show($"Invalid data point detected: {cs.Date}", "Data Validation Issue");
                        // Optional: You could handle invalid data here (e.g., remove or mark it).
                    }
                }

                // Notify the user that data binding was successful.
                MessageBox.Show("Data bound successfully.", "Success");
            }
            catch (Exception ex)
            {
                // Catch and display any errors that occur during data binding.
                MessageBox.Show($"Error during data binding: {ex.Message}", "Binding Error");
            }
        }

        /// <summary>
        /// Calculates Fibonacci retracement levels based on the high and low prices of a wave.
        /// </summary>
        /// <param name="high">The highest price in the selected wave.</param>
        /// <param name="low">The lowest price in the selected wave.</param>
        /// <returns>
        /// A list of decimal values representing Fibonacci levels between the high and low prices.
        /// </returns>
        private List<decimal> CalculateFibonacciLevels(decimal high, decimal low)
        {
            // Check if the high and low prices are the same, which would make Fibonacci calculation invalid.
            if (high == low)
            {
                MessageBox.Show("Invalid wave: High and Low prices are the same. Fibonacci levels cannot be calculated.", "Error");
                return new List<decimal>(); // Return an empty list as no levels can be computed.
            }

            // Calculate Fibonacci levels using standard ratios.
            var levels = new List<decimal>
            {
                low, // 0% level (lowest price in the wave).
                low + (high - low) * 0.236m, // 23.6% retracement level.
                low + (high - low) * 0.382m, // 38.2% retracement level.
                low + (high - low) * 0.5m,   // 50% retracement level.
                low + (high - low) * 0.618m, // 61.8% retracement level.
                low + (high - low) * 0.764m, // 76.4% retracement level.
                high // 100% level (highest price in the wave).
            };

            // Return the list of calculated Fibonacci levels.
            return levels;
        }


        /// <summary>
        /// Predicts the next price (high or low) based on the current high and low prices.
        /// Utilizes the golden ratio (1.618) to calculate the prediction.
        /// </summary>
        /// <param name="currentHigh">The current high price.</param>
        /// <param name="currentLow">The current low price.</param>
        /// <param name="predictHigh">A boolean indicating whether to predict the next high price (true) or low price (false).</param>
        /// <returns>The predicted next high or low price.</returns>
        private decimal PredictNextPrice(decimal currentHigh, decimal currentLow, bool predictHigh)
        {
            // Calculate the price range between the current high and low.
            decimal range = currentHigh - currentLow;

            // Use the golden ratio (1.618) as the adjustment factor for prediction.
            decimal adjustmentFactor = 1.618m;

            // Return the predicted price:
            // If predicting the next high, add the adjusted range to the current high.
            // If predicting the next low, subtract the adjusted range from the current low.
            return predictHigh ? currentHigh + (range * adjustmentFactor) : currentLow - (range * adjustmentFactor);
        }

        /// <summary>
        /// Displays the predicted high and low prices as annotations on the chart.
        /// </summary>
        /// <param name="predictedHigh">The predicted next high price.</param>
        /// <param name="predictedLow">The predicted next low price.</param>
        private void DisplayPrediction(decimal predictedHigh, decimal predictedLow)
        {
            // Create a string containing the predicted high and low prices.
            string predictionText = $"Predicted High: {predictedHigh:F2}\nPredicted Low: {predictedLow:F2}";

            // Create a text annotation for displaying the prediction on the chart.
            var annotation = new TextAnnotation
            {
                Text = predictionText, // Set the annotation text to the prediction.
                ForeColor = Color.Purple, // Set the text color to purple for visibility.
                Font = new Font("Arial", 10, FontStyle.Bold), // Use bold Arial font of size 10.
                AxisX = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisX, // Anchor the annotation to the chart's X-axis.
                AxisY = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY, // Anchor the annotation to the chart's Y-axis.

                // Position the annotation slightly ahead of the last candlestick's date.
                AnchorX = boundCandlesticks.Last().Date.ToOADate() + 1,

                // Position the annotation at the midpoint of the predicted high and low prices.
                AnchorY = (double)((predictedHigh + predictedLow) / 2)
            };

            // Add the annotation to the chart for rendering.
            chart_OHLCV.Annotations.Add(annotation);
        }

        /// <summary>
        /// Event handler for the button click to predict the next high and low prices.
        /// Uses the last candlestick's high and low prices for prediction.
        /// </summary>
        /// <param name="sender">The button triggering the event.</param>
        /// <param name="e">Event arguments associated with the button click.</param>
        private void button_PredictNext_Click(object sender, EventArgs e)
        {
            // Retrieve the high and low prices from the last candlestick.
            var lastHigh = boundCandlesticks.Last().High;
            var lastLow = boundCandlesticks.Last().Low;

            // Predict the next high and low prices.
            decimal predictedHigh = PredictNextPrice(lastHigh, lastLow, true);
            decimal predictedLow = PredictNextPrice(lastHigh, lastLow, false);

            // Display the predictions on the chart as annotations.
            DisplayPrediction(predictedHigh, predictedLow);
        }


        /// <summary>
        /// Calculates the beauty of a single candlestick based on its proximity to Fibonacci levels.
        /// </summary>
        /// <param name="candlestick">The candlestick to analyze.</param>
        /// <param name="fibonacciLevels">The list of Fibonacci levels.</param>
        /// <param name="leewayPercentage">The leeway percentage for beauty calculations.</param>
        /// <returns>The beauty score for the candlestick.</returns>
        private decimal CalculateBeauty(Candlestick candlestick, List<decimal> fibonacciLevels, decimal leewayPercentage)
        {
            decimal beauty = 0;

            // Iterate through each Fibonacci level
            foreach (var level in fibonacciLevels)
            {
                // Calculate the leeway range based on the percentage
                decimal leeway = level * leewayPercentage / 100m;

                // Check if any candlestick attribute is within the leeway range of the Fibonacci level
                if (Math.Abs(candlestick.High - level) <= leeway ||
                    Math.Abs(candlestick.Low - level) <= leeway ||
                    Math.Abs(candlestick.Open - level) <= leeway ||
                    Math.Abs(candlestick.Close - level) <= leeway)
                {
                    beauty++; // Increment the beauty score for each match
                }
            }

            return beauty; // Return the total beauty score for the candlestick
        }

        /// <summary>
        /// Computes the overall beauty of a wave by summing the beauty of all its candlesticks
        /// with respect to the Fibonacci levels.
        /// </summary>
        /// <param name="waveCandlesticks">The list of candlesticks in the wave.</param>
        /// <param name="fibonacciLevels">The list of Fibonacci levels.</param>
        /// <param name="leewayPercentage">The leeway percentage for beauty calculations.</param>
        /// <returns>The total beauty score for the wave.</returns>
        private int ComputeOverallWaveBeauty(List<Candlestick> waveCandlesticks, List<decimal> fibonacciLevels, decimal leewayPercentage)
        {
            int totalBeauty = 0;

            // Iterate through each candlestick in the wave
            foreach (var candlestick in waveCandlesticks)
            {
                // Check if the candlestick matches any Fibonacci level within the leeway range
                foreach (var level in fibonacciLevels)
                {
                    decimal leeway = level * leewayPercentage / 100m;
                    if ((candlestick.High >= level - leeway && candlestick.High <= level + leeway) ||
                        (candlestick.Low >= level - leeway && candlestick.Low <= level + leeway) ||
                        (candlestick.Open >= level - leeway && candlestick.Open <= level + leeway) ||
                        (candlestick.Close >= level - leeway && candlestick.Close <= level + leeway))
                    {
                        totalBeauty++; // Increment the beauty score
                    }
                }
            }

            return totalBeauty; // Return the total beauty score for the wave
        }

        /// <summary>
        /// Computes the overall beauty of a wave for a specific price within a leeway range.
        /// </summary>
        /// <param name="waveCandlesticks">The list of candlesticks in the wave.</param>
        /// <param name="price">The specific price to analyze.</param>
        /// <param name="leewayPercentage">The leeway percentage for beauty calculations.</param>
        /// <returns>The beauty score for the wave at the specified price.</returns>
        private decimal ComputeOverallWaveBeautyForPrice(List<Candlestick> waveCandlesticks, decimal price, decimal leewayPercentage)
        {
            decimal totalBeauty = 0;

            // Calculate the leeway range
            decimal leeway = price * leewayPercentage / 100m;
            decimal lowerBound = price - leeway;
            decimal upperBound = price + leeway;

            // Iterate through the candlesticks in the wave
            foreach (var candlestick in waveCandlesticks)
            {
                // Check if any candlestick attribute falls within the leeway range
                if ((candlestick.High >= lowerBound && candlestick.High <= upperBound) ||
                    (candlestick.Low >= lowerBound && candlestick.Low <= upperBound) ||
                    (candlestick.Open >= lowerBound && candlestick.Open <= upperBound) ||
                    (candlestick.Close >= lowerBound && candlestick.Close <= upperBound))
                {
                    totalBeauty++; // Increment the beauty score
                }
            }

            return totalBeauty; // Return the total beauty score for the wave at the specified price
        }

        /// <summary>
        /// Computes the beauty of the wave's candlesticks and displays markers for Fibonacci confirmations.
        /// </summary>
        /// <param name="fibonacciLevels">The list of Fibonacci levels.</param>
        /// <param name="startIndex">The starting index of the wave.</param>
        /// <param name="endIndex">The ending index of the wave.</param>
        private void ComputeAndDisplayBeautyWithMarkers(List<decimal> fibonacciLevels, int startIndex, int endIndex)
        {
            // Total beauty score for the wave
            decimal totalBeauty = 0;

            // Iterate through the candlesticks in the selected wave
            for (int i = startIndex; i <= endIndex; i++)
            {
                var candlestick = boundCandlesticks[i];

                // Calculate the beauty score for the current candlestick
                decimal candlestickBeauty = CalculateBeauty(candlestick, fibonacciLevels, 5m); // 5% leeway for confirmations
                totalBeauty += candlestickBeauty;

                // Add markers for Fibonacci confirmations
                foreach (var level in fibonacciLevels)
                {
                    decimal leeway = level * 0.05m; // 5% leeway
                    if (Math.Abs(candlestick.High - level) <= leeway || Math.Abs(candlestick.Low - level) <= leeway)
                    {
                        // Create a marker annotation for the Fibonacci confirmation
                        var markerAnnotation = new TextAnnotation
                        {
                            Text = "•", // Use a bullet character to simulate a dot
                            ForeColor = Color.DarkSlateGray,
                            Font = new Font("Arial", 12, FontStyle.Bold), // Adjust size to make it appear as a dot
                            AxisX = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisX,
                            AxisY = chart_OHLCV.ChartAreas["ChartArea_OHLC"].AxisY,
                            AnchorX = candlestick.Date.ToOADate(), // Anchor to the candlestick's date
                            AnchorY = (double)level // Align with the Fibonacci level
                        };

                        // Add the marker annotation to the chart
                        chart_OHLCV.Annotations.Add(markerAnnotation);
                    }
                }
            }

            // Optional: Display the total beauty score of the wave
            // MessageBox.Show($"Total Beauty of the Wave: {totalBeauty}", "Wave Beauty");
        }


        private Dictionary<decimal, decimal> ComputeBeautyAtPrices(List<Candlestick> waveCandlesticks, decimal low, decimal high, List<decimal> fibonacciLevels, decimal leewayPercentage)
        {
            // Dictionary to store price vs beauty
            Dictionary<decimal, decimal> priceToBeautyMap = new Dictionary<decimal, decimal>();

            // Include Fibonacci levels as key prices
            var prices = new List<decimal>(fibonacciLevels);

            // Add incremental steps between low and high
            decimal step = (high - low) / 100m; // 100 intervals
            for (decimal price = low; price <= high; price += step)
            {
                if (!prices.Contains(price)) // Avoid duplicate Fibonacci levels
                {
                    prices.Add(price);
                }
            }

            // Sort prices for proper mapping
            prices.Sort();

            // Compute beauty for each price
            foreach (var price in prices)
            {
                decimal beauty = ComputeOverallWaveBeautyForPrice(waveCandlesticks, price, leewayPercentage);
                priceToBeautyMap[price] = beauty;
            }

            return priceToBeautyMap;
        }


        private void GenerateBeautyVsPriceChart(List<Candlestick> waveCandlesticks, decimal waveLow, decimal waveHigh, List<decimal> fibonacciLevels, decimal leewayPercentage)
        {
           

            // Extend the price range by 25% of the wave's height
            decimal waveHeight = waveHigh - waveLow;
            decimal extendedLow = waveLow - waveHeight * 0.25m;
            decimal extendedHigh = waveHigh + waveHeight * 0.25m;

            // Create a dictionary to store beauty vs. price values
            var beautyVsPrice = new Dictionary<decimal, decimal>();

            // Iterate through the price range and compute beauty for each price
            for (decimal price = extendedLow; price <= extendedHigh; price += waveHeight / 100m) // 100 steps
            {
                decimal beauty = ComputeOverallWaveBeautyForPrice(waveCandlesticks, price, leewayPercentage);
                beautyVsPrice[price] = beauty;
            }

            // Clear existing points in the chart
            var beautySeries = chart_OHLCV.Series["Series_Beauty"];
            beautySeries.Points.Clear();

            // Add the computed beauty vs. price data to the chart
            foreach (var kvp in beautyVsPrice)
            {
                chart_OHLCV.Series["Series_Beauty"].Points.AddXY((double)kvp.Key, (double)kvp.Value);
            }
            chart_OHLCV.Series["Series_Beauty"].XValueType = ChartValueType.Double;
            chart_OHLCV.Series["Series_Beauty"].YValueType = ChartValueType.Double;
            // Configure the chart's appearance
            var beautyChartArea = chart_OHLCV.ChartAreas["ChartArea_Beauty"];
            beautyChartArea.AxisX.Title = "Price";
            beautyChartArea.AxisY.Title = "Beauty";
            beautyChartArea.AxisX.LabelStyle.Format = "0.00";
            beautyChartArea.AxisY.LabelStyle.Format = "0.00";
            beautyChartArea.AxisX.Minimum = (double)extendedLow;
            beautyChartArea.AxisX.Maximum = (double)extendedHigh;
            beautyChartArea.AxisY.Minimum = 0; // Beauty cannot be negative
                                               // Check if there are any points in the series
            if (beautySeries.Points.Count > 0)
            {
                // Calculate the maximum value for the Y-axis
                beautyChartArea.AxisY.Maximum = beautySeries.Points.Max(p => p.YValues[0]) * 1.1; // Add 10% buffer
            }
            else
            {
                // Default Y-axis maximum if no points exist
                beautyChartArea.AxisY.Maximum = 1; // Set to 1 or another default value
            }


            // Refresh the chart
            chart_OHLCV.Invalidate();
            chart_OHLCV.Update();
        }


        private void chart_OHLCV_Click(object sender, EventArgs e)
        {

        }

        private void hScrollBar_Start_Scroll_1(object sender, ScrollEventArgs e)
        {

        }

        private void hScrollBar_End_Scroll_1(object sender, ScrollEventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Call the button_PredictNext_Click functionality
            button_PredictNext_Click(sender, e);
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            

        }

        private void UpdateNumericUpDownRange(decimal waveLow, decimal waveHigh)
        {
            numericUpDown1.Minimum = waveLow;
            numericUpDown1.Maximum = waveHigh;
            numericUpDown1.Value = (waveLow + waveHigh) / 2; // Default to the midpoint of the range
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Use the exact value entered by the user
                decimal selectedPrice = numericUpDown1.Value;

                // Ensure a valid wave is selected
                if (startWaveIndex >= 0 && endWaveIndex > startWaveIndex)
                {
                    var waveCandlesticks = boundCandlesticks.Skip(startWaveIndex).Take(endWaveIndex - startWaveIndex + 1).ToList();

                    // Define leeway for beauty calculations
                    decimal leewayPercentage = 5m;

                    // Compute beauty for the exact selected price
                    decimal beautyScore = ComputeOverallWaveBeautyForPrice(waveCandlesticks, selectedPrice, leewayPercentage);

                    // Display the beauty score to the user
                    MessageBox.Show($"Beauty Score for ${selectedPrice:F2}: {beautyScore}", "Beauty Score");
                }
                else
                {
                    MessageBox.Show("Please select a valid wave before calculating the beauty score.", "Invalid Wave");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error");
            }
        }



    }

    public static class ChartHelperExtensions
    {
        /// <summary>
        /// Converts an ElementPosition to a Rectangle based on the chart's size.
        /// </summary>
        /// <param name="position">The ElementPosition to convert.</param>
        /// <param name="chartSize">The size of the chart.</param>
        /// <returns>A Rectangle representing the position.</returns>
        public static Rectangle ToRectangle(this ElementPosition position, Size chartSize)
        {
            return new Rectangle(
                (int)(position.X / 100 * chartSize.Width),
                (int)(position.Y / 100 * chartSize.Height),
                (int)(position.Width / 100 * chartSize.Width),
                (int)(position.Height / 100 * chartSize.Height)
            );
        }
    }

}