package com.google.crypto.tink.daead;

import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.AesSivKeyFormat;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class DeterministicAeadKeyTemplates {
    public static final KeyTemplate AES256_SIV = createAesSivKeyTemplate(64);

    private DeterministicAeadKeyTemplates() {
    }

    public static KeyTemplate createAesSivKeyTemplate(int i) {
        KeyTemplate.Builder value = KeyTemplate.newBuilder().setValue(AesSivKeyFormat.newBuilder().setKeySize(i).build().toByteString());
        PrimitiveConstructor primitiveConstructor = AesSivKeyManager.a;
        return value.setTypeUrl(DeterministicAeadConfig.AES_SIV_TYPE_URL).setOutputPrefixType(OutputPrefixType.TINK).build();
    }
}
