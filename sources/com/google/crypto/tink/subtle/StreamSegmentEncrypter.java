package com.google.crypto.tink.subtle;

import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface StreamSegmentEncrypter {
    void a(ByteBuffer byteBuffer, boolean z, ByteBuffer byteBuffer2);

    void b(ByteBuffer byteBuffer, ByteBuffer byteBuffer2, ByteBuffer byteBuffer3);

    ByteBuffer c();
}
