package com.google.crypto.tink.signature;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Ed25519PublicKey extends SignaturePublicKey {
    public final Ed25519Parameters a;
    public final Bytes b;
    public final Bytes c;
    public final Integer d;

    public Ed25519PublicKey(Ed25519Parameters ed25519Parameters, Bytes bytes, Bytes bytes2, Integer num) {
        this.a = ed25519Parameters;
        this.b = bytes;
        this.c = bytes2;
        this.d = num;
    }

    public static Ed25519PublicKey create(Ed25519Parameters.Variant variant, Bytes bytes, @Nullable Integer num) throws GeneralSecurityException {
        Bytes legacyOutputPrefix;
        Ed25519Parameters ed25519ParametersCreate = Ed25519Parameters.create(variant);
        Ed25519Parameters.Variant variant2 = Ed25519Parameters.Variant.NO_PREFIX;
        if (!variant.equals(variant2) && num == null) {
            gi0.h(variant, "For given Variant ", " the value of idRequirement must be non-null");
            return null;
        }
        if (variant == variant2 && num != null) {
            p5.j("For given Variant NO_PREFIX the value of idRequirement must be null");
            return null;
        }
        if (bytes.size() != 32) {
            throw new GeneralSecurityException("Ed25519 key must be constructed with key of length 32 bytes, not " + bytes.size());
        }
        if (ed25519ParametersCreate.getVariant() == variant2) {
            legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
        } else if (ed25519ParametersCreate.getVariant() == Ed25519Parameters.Variant.CRUNCHY || ed25519ParametersCreate.getVariant() == Ed25519Parameters.Variant.LEGACY) {
            legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(num.intValue());
        } else {
            if (ed25519ParametersCreate.getVariant() != Ed25519Parameters.Variant.TINK) {
                jj1.c(ed25519ParametersCreate.getVariant(), "Unknown Variant: ");
                return null;
            }
            legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(num.intValue());
        }
        return new Ed25519PublicKey(ed25519ParametersCreate, bytes, legacyOutputPrefix, num);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof Ed25519PublicKey)) {
            return false;
        }
        Ed25519PublicKey ed25519PublicKey = (Ed25519PublicKey) key;
        return ed25519PublicKey.a.equals(this.a) && ed25519PublicKey.b.equals(this.b) && Objects.equals(ed25519PublicKey.d, this.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    public Bytes getPublicKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey, com.google.crypto.tink.Key
    public Ed25519Parameters getParameters() {
        return this.a;
    }

    public static Ed25519PublicKey create(Bytes bytes) {
        return create(Ed25519Parameters.Variant.NO_PREFIX, bytes, null);
    }
}
