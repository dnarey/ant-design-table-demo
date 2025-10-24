-- Create the Attachments table with all-lowercase, unquoted column names
CREATE TABLE public.attachments (
    attachmentid UUID PRIMARY KEY,
    name VARCHAR(255),
    filetype VARCHAR(50),
    uploadedby VARCHAR(255),
    uploadeddatetime TIMESTAMP WITH TIME ZONE NOT NULL,
    version INTEGER NOT NULL
);

-- Insert 50 rows of dummy data
INSERT INTO public.attachments
  (attachmentid, name, filetype, uploadedby, uploadeddatetime, version)
SELECT
  gen_random_uuid(),
  'sample-file-' || s.i || '.' || (ARRAY['pdf','png','txt','zip'])[1 + (s.i % 4)],
  (ARRAY['application/pdf','image/png','text/plain','application/zip'])[1 + (s.i % 4)],
  (ARRAY['admin@system.com','jane.doe@example.com','john.smith@example.com'])[1 + (s.i % 3)],
  (NOW() - (s.i || ' days')::INTERVAL),
  1
FROM generate_series(1, 50) AS s(i);