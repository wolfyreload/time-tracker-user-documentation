
DELETE FROM TimeCapture
WHERE TimeCaptureID IN
(
    SELECT t2.TimeCaptureID
    FROM TimeCapture t1
    INNER JOIN TimeCapture t2 ON
        t1.StartTime BETWEEN t2.StartTime AND t2.EndTime
        AND t1.EndTime BETWEEN t2.StartTime AND t2.EndTime
        AND t1.TimeCaptureID <> t2.TimeCaptureID
);

DELETE FROM TimeCapture
WHERE TimeCaptureID IN
(
    SELECT t1.TimeCaptureID
    FROM TimeCapture t1
    INNER JOIN TimeCapture t2 ON
        t1.StartTime BETWEEN t2.StartTime AND t2.EndTime
        AND t1.EndTime BETWEEN t2.StartTime AND t2.EndTime
        AND t1.TimeCaptureID <> t2.TimeCaptureID
)