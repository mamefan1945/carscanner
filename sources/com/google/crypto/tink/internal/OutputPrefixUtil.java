package com.google.crypto.tink.internal;

import com.google.crypto.tink.util.Bytes;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OutputPrefixUtil {
    public static final Bytes EMPTY_PREFIX = Bytes.copyFrom(new byte[0]);
    public static final byte LEGACY_START_BYTE = 0;
    public static final int NON_EMPTY_PREFIX_SIZE = 5;
    public static final byte TINK_START_BYTE = 1;

    private OutputPrefixUtil() {
    }

    public static final Bytes getLegacyOutputPrefix(int i) {
        return Bytes.copyFrom(ByteBuffer.allocate(5).put((byte) 0).putInt(i).array());
    }

    public static final Bytes getTinkOutputPrefix(int i) {
        return Bytes.copyFrom(ByteBuffer.allocate(5).put((byte) 1).putInt(i).array());
    }
}
