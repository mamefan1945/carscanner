package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.KeysetHandle;
import com.google.crypto.tink.RegistryConfiguration;
import com.google.crypto.tink.StreamingAead;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class StreamingAeadFactory {
    private StreamingAeadFactory() {
    }

    public static StreamingAead getPrimitive(KeysetHandle keysetHandle) {
        StreamingAeadWrapper.register();
        return (StreamingAead) keysetHandle.getPrimitive(RegistryConfiguration.get(), StreamingAead.class);
    }
}
