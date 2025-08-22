# Hourglass Integration Setup Guide

## Step 1: Create API Key in Hourglass

1. Navigate to <https://hourglass.ewx.co.za/user/my-api-keys>
2. Select **Create New API Key**
3. Set the **Validity Period (Months)** and click **Create API Key**
4. Copy your API Key from the next screen (you can never see it again)

## Step 2: Configure TimeTracker Integration

1. Open TimeTracker at <http://127.0.0.1:8093>
2. Navigate to **Administration >> Hourglass Integration**
3. Configure the integration:
   - Turn on **Enable Integration**
   - Paste your Hourglass URL into the **Hourglass URL** field: `https://hourglass.ewx.co.za`
   - Paste your API Key into the **Hourglass API Key** field
   - Click **Test Key** to verify the connection
   - Click **Import Hourglass Project Data** to import your available clients, projects, and activities from Hourglass
   - Click **Save** to apply the settings

## Step 3: Using the Integration

1. **Time Capture**: Capture your time as usual, ensuring you use the client, project, and activity names that match those in Hourglass
2. **Submit to Hourglass**: To capture time from TimeTracker to Hourglass:
   - Click the **Summary** button
   - Click the **Capture Hourglass** button

## Important Notes and Limitations

⚠️ **Please be aware of the following caveats when using the Hourglass integration:**

1. **Billable vs Non-billable**: If a project has both billable and non-billable options, the system will always choose billable. You'll need to manually update non-billable entries in Hourglass.

2. **Minimum Time Rounding**: Time entries below the project's minimum time in Hourglass will be rounded up automatically.
   - *Example*: If the minimum time is 15 minutes and you capture 10 minutes, it will be rounded up to 15 minutes.

3. **Time Updates**:
   - **Increasing time**: If you increase captured time in TimeTracker, it will update the existing Hourglass entry
   - **Decreasing time**: If you decrease time in TimeTracker, the Hourglass entry will **not** be updated

4. **Project Matching**: Time entries for projects that don't exist in Hourglass will be ignored during synchronization.

5. **After Hours Time**: Currently not supported for automatic marking. You'll need to manually mark entries as "After hours" in Hourglass after pushing from TimeTracker.

