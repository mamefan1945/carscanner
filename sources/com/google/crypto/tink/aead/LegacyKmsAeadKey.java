package com.google.crypto.tink.aead;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.Bytes;
import defpackage.p5;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyKmsAeadKey extends AeadKey {
    public final LegacyKmsAeadParameters a;
    public final Bytes b;
    public final Integer c;

    public LegacyKmsAeadKey(LegacyKmsAeadParameters legacyKmsAeadParameters, Bytes bytes, Integer num) {
        this.a = legacyKmsAeadParameters;
        this.b = bytes;
        this.c = num;
    }

    public static LegacyKmsAeadKey create(LegacyKmsAeadParameters legacyKmsAeadParameters, @Nullable Integer num) throws GeneralSecurityException {
        Bytes bytesCopyFrom;
        if (legacyKmsAeadParameters.variant() == LegacyKmsAeadParameters.Variant.TINK) {
            if (num == null) {
                p5.j("For given Variant TINK the value of idRequirement must be non-null");
                return null;
            }
            bytesCopyFrom = Bytes.copyFrom(ByteBuffer.allocate(5).put((byte) 1).putInt(num.intValue()).array());
        } else {
            if (legacyKmsAeadParameters.variant() != LegacyKmsAeadParameters.Variant.NO_PREFIX) {
                throw new GeneralSecurityException("Unknown Variant: " + legacyKmsAeadParameters.variant());
            }
            if (num != null) {
                p5.j("For given Variant NO_PREFIX the value of idRequirement must be null");
                return null;
            }
            bytesCopyFrom = Bytes.copyFrom(new byte[0]);
        }
        return new LegacyKmsAeadKey(legacyKmsAeadParameters, bytesCopyFrom, num);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof LegacyKmsAeadKey)) {
            return false;
        }
        LegacyKmsAeadKey legacyKmsAeadKey = (LegacyKmsAeadKey) key;
        return legacyKmsAeadKey.a.equals(this.a) && Objects.equals(legacyKmsAeadKey.c, this.c);
    }

    @Override // com.google.crypto.tink.Key
    public Integer getIdRequirementOrNull() {
        return this.c;
    }

    @Override // com.google.crypto.tink.aead.AeadKey
    public Bytes getOutputPrefix() {
        return this.b;
    }

    @Override // com.google.crypto.tink.aead.AeadKey, com.google.crypto.tink.Key
    public LegacyKmsAeadParameters getParameters() {
        return this.a;
    }

    public static LegacyKmsAeadKey create(LegacyKmsAeadParameters legacyKmsAeadParameters) {
        return create(legacyKmsAeadParameters, null);
    }
}
