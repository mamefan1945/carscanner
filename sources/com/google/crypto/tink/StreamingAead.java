package com.google.crypto.tink;

import java.io.InputStream;
import java.io.OutputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface StreamingAead {
    InputStream newDecryptingStream(InputStream inputStream, byte[] bArr);

    OutputStream newEncryptingStream(OutputStream outputStream, byte[] bArr);
}
