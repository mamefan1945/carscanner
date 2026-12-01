package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.subtle.Base64;
import com.google.errorprone.annotations.Immutable;
import defpackage.my1;
import defpackage.p5;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;
import java.util.Optional;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class JwtEcdsaPublicKey extends JwtSignaturePublicKey {
    public final JwtEcdsaParameters a;
    public final ECPoint b;
    public final Optional c;
    public final Optional d;

    public JwtEcdsaPublicKey(JwtEcdsaParameters jwtEcdsaParameters, ECPoint eCPoint, Optional optional, Optional optional2) {
        this.a = jwtEcdsaParameters;
        this.b = eCPoint;
        this.c = optional;
        this.d = optional2;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof JwtEcdsaPublicKey)) {
            return false;
        }
        JwtEcdsaPublicKey jwtEcdsaPublicKey = (JwtEcdsaPublicKey) key;
        return jwtEcdsaPublicKey.a.equals(this.a) && jwtEcdsaPublicKey.b.equals(this.b) && jwtEcdsaPublicKey.c.equals(this.c);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return (Integer) this.d.orElse(null);
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePublicKey
    public Optional<String> getKid() {
        return this.c;
    }

    public ECPoint getPublicPoint() {
        return this.b;
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePublicKey, com.google.crypto.tink.Key
    public JwtEcdsaParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public Optional a;
        public Optional b;
        public Optional c;
        public Optional d;

        private Builder() {
            this.a = Optional.empty();
            this.b = Optional.empty();
            this.c = Optional.empty();
            this.d = Optional.empty();
        }

        public JwtEcdsaPublicKey build() throws GeneralSecurityException {
            Optional optionalEmpty;
            if (!this.a.isPresent()) {
                p5.j("Cannot build without parameters");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("Cannot build without public point");
                return null;
            }
            EllipticCurvesUtil.checkPointOnCurve((ECPoint) this.b.get(), ((JwtEcdsaParameters) this.a.get()).getAlgorithm().b.getCurve());
            if (((JwtEcdsaParameters) this.a.get()).hasIdRequirement() && !this.c.isPresent()) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!((JwtEcdsaParameters) this.a.get()).hasIdRequirement() && this.c.isPresent()) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            JwtEcdsaParameters jwtEcdsaParameters = (JwtEcdsaParameters) this.a.get();
            ECPoint eCPoint = (ECPoint) this.b.get();
            if (((JwtEcdsaParameters) this.a.get()).getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID)) {
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy BASE64_ENCODED_KEY_ID");
                    return null;
                }
                optionalEmpty = Optional.of(Base64.urlSafeEncode(ByteBuffer.allocate(4).putInt(((Integer) this.c.get()).intValue()).array()));
            } else if (((JwtEcdsaParameters) this.a.get()).getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.CUSTOM)) {
                if (!this.d.isPresent()) {
                    p5.j("customKid needs to be set for KidStrategy CUSTOM");
                    return null;
                }
                optionalEmpty = this.d;
            } else {
                if (!((JwtEcdsaParameters) this.a.get()).getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.IGNORED)) {
                    my1.k("Unknown kid strategy");
                    return null;
                }
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy IGNORED");
                    return null;
                }
                optionalEmpty = Optional.empty();
            }
            return new JwtEcdsaPublicKey(jwtEcdsaParameters, eCPoint, optionalEmpty, this.c);
        }

        public Builder setCustomKid(String str) {
            this.d = Optional.of(str);
            return this;
        }

        public Builder setIdRequirement(Integer num) {
            this.c = Optional.of(num);
            return this;
        }

        public Builder setParameters(JwtEcdsaParameters jwtEcdsaParameters) {
            this.a = Optional.of(jwtEcdsaParameters);
            return this;
        }

        public Builder setPublicPoint(ECPoint eCPoint) {
            this.b = Optional.of(eCPoint);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
