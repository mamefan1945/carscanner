package com.google.crypto.tink;

import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.MessageLite;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface KeyManager<P> {
    String getKeyType();

    Object getPrimitive(ByteString byteString);

    Class getPrimitiveClass();

    MessageLite newKey(ByteString byteString);

    MessageLite newKey(MessageLite messageLite);

    KeyData newKeyData(ByteString byteString);
}
