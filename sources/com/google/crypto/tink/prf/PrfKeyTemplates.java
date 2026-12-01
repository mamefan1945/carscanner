package com.google.crypto.tink.prf;

import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.AesCmacPrfKeyFormat;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.HkdfPrfKeyFormat;
import com.google.crypto.tink.proto.HkdfPrfParams;
import com.google.crypto.tink.proto.HmacPrfKeyFormat;
import com.google.crypto.tink.proto.HmacPrfParams;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class PrfKeyTemplates {
    public static final KeyTemplate AES_CMAC_PRF;
    public static final KeyTemplate HKDF_SHA256;
    public static final KeyTemplate HMAC_SHA256_PRF;
    public static final KeyTemplate HMAC_SHA512_PRF;

    static {
        HkdfPrfKeyFormat.Builder keySize = HkdfPrfKeyFormat.newBuilder().setKeySize(32);
        HkdfPrfParams.Builder builderNewBuilder = HkdfPrfParams.newBuilder();
        HashType hashType = HashType.SHA256;
        KeyTemplate.Builder typeUrl = KeyTemplate.newBuilder().setValue(keySize.setParams(builderNewBuilder.setHash(hashType)).build().toByteString()).setTypeUrl(HkdfPrfKeyManager.staticKeyType());
        OutputPrefixType outputPrefixType = OutputPrefixType.RAW;
        HKDF_SHA256 = typeUrl.setOutputPrefixType(outputPrefixType).build();
        HMAC_SHA256_PRF = a(32, hashType);
        HMAC_SHA512_PRF = a(64, HashType.SHA512);
        AesCmacPrfKeyFormat aesCmacPrfKeyFormatBuild = AesCmacPrfKeyFormat.newBuilder().setKeySize(32).build();
        KeyTemplate.Builder builderNewBuilder2 = KeyTemplate.newBuilder();
        PrimitiveConstructor primitiveConstructor = AesCmacPrfKeyManager.a;
        AES_CMAC_PRF = builderNewBuilder2.setTypeUrl("type.googleapis.com/google.crypto.tink.AesCmacPrfKey").setValue(aesCmacPrfKeyFormatBuild.toByteString()).setOutputPrefixType(outputPrefixType).build();
    }

    private PrfKeyTemplates() {
    }

    public static KeyTemplate a(int i, HashType hashType) {
        HmacPrfKeyFormat hmacPrfKeyFormatBuild = HmacPrfKeyFormat.newBuilder().setParams(HmacPrfParams.newBuilder().setHash(hashType).build()).setKeySize(i).build();
        KeyTemplate.Builder builderNewBuilder = KeyTemplate.newBuilder();
        PrimitiveConstructor primitiveConstructor = HmacPrfKeyManager.a;
        return builderNewBuilder.setTypeUrl("type.googleapis.com/google.crypto.tink.HmacPrfKey").setValue(hmacPrfKeyFormatBuild.toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build();
    }
}
