package com.google.crypto.tink.aead;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class XAesGcmKey extends AeadKey {
    public final XAesGcmParameters a;
    public final SecretBytes b;
    public final Bytes c;
    public final Integer d;

    public XAesGcmKey(XAesGcmParameters xAesGcmParameters, SecretBytes secretBytes, Bytes bytes, Integer num) {
        this.a = xAesGcmParameters;
        this.b = secretBytes;
        this.c = bytes;
        this.d = num;
    }

    public static XAesGcmKey create(XAesGcmParameters xAesGcmParameters, SecretBytes secretBytes, @Nullable Integer num) throws GeneralSecurityException {
        XAesGcmParameters.Variant variant = xAesGcmParameters.getVariant();
        XAesGcmParameters.Variant variant2 = XAesGcmParameters.Variant.NO_PREFIX;
        if (variant != variant2 && num == null) {
            throw new GeneralSecurityException("For given Variant " + xAesGcmParameters.getVariant() + " the value of idRequirement must be non-null");
        }
        if (xAesGcmParameters.getVariant() == variant2 && num != null) {
            p5.j("For given Variant NO_PREFIX the value of idRequirement must be null");
            return null;
        }
        if (secretBytes.size() == 32) {
            return new XAesGcmKey(xAesGcmParameters, secretBytes, getOutputPrefix(xAesGcmParameters, num), num);
        }
        throw new GeneralSecurityException("XAesGcmKey key must be constructed with key of length 32 bytes, not " + secretBytes.size());
    }

    private static Bytes getOutputPrefix(XAesGcmParameters xAesGcmParameters, @Nullable Integer num) {
        if (xAesGcmParameters.getVariant() == XAesGcmParameters.Variant.NO_PREFIX) {
            return OutputPrefixUtil.EMPTY_PREFIX;
        }
        if (xAesGcmParameters.getVariant() == XAesGcmParameters.Variant.TINK) {
            return OutputPrefixUtil.getTinkOutputPrefix(num.intValue());
        }
        jj1.c(xAesGcmParameters.getVariant(), "Unknown Variant: ");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof XAesGcmKey)) {
            return false;
        }
        XAesGcmKey xAesGcmKey = (XAesGcmKey) key;
        return xAesGcmKey.a.equals(this.a) && xAesGcmKey.b.equalsSecretBytes(this.b) && Objects.equals(xAesGcmKey.d, this.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    public SecretBytes getKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.aead.AeadKey, com.google.crypto.tink.Key
    public XAesGcmParameters getParameters() {
        return this.a;
    }

    @Override // com.google.crypto.tink.aead.AeadKey
    public Bytes getOutputPrefix() {
        return this.c;
    }
}
