package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.subtle.Base64;
import defpackage.b2;
import defpackage.my1;
import defpackage.p5;
import java.math.BigInteger;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Optional;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtRsaSsaPkcs1PublicKey extends JwtSignaturePublicKey {
    public final JwtRsaSsaPkcs1Parameters a;
    public final BigInteger b;
    public final Optional c;
    public final Optional d;

    public JwtRsaSsaPkcs1PublicKey(JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters, BigInteger bigInteger, Optional optional, Optional optional2) {
        this.a = jwtRsaSsaPkcs1Parameters;
        this.b = bigInteger;
        this.c = optional;
        this.d = optional2;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof JwtRsaSsaPkcs1PublicKey)) {
            return false;
        }
        JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey = (JwtRsaSsaPkcs1PublicKey) key;
        return jwtRsaSsaPkcs1PublicKey.a.equals(this.a) && jwtRsaSsaPkcs1PublicKey.b.equals(this.b) && jwtRsaSsaPkcs1PublicKey.d.equals(this.d) && jwtRsaSsaPkcs1PublicKey.c.equals(this.c);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return (Integer) this.c.orElse(null);
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePublicKey
    public Optional<String> getKid() {
        return this.d;
    }

    public BigInteger getModulus() {
        return this.b;
    }

    @Override // com.google.crypto.tink.jwt.JwtSignaturePublicKey, com.google.crypto.tink.Key
    public JwtRsaSsaPkcs1Parameters getParameters() {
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

        public JwtRsaSsaPkcs1PublicKey build() {
            Optional optionalEmpty;
            if (!this.a.isPresent()) {
                p5.j("Cannot build without parameters");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("Cannot build without modulus");
                return null;
            }
            int iBitLength = ((BigInteger) this.b.get()).bitLength();
            int modulusSizeBits = ((JwtRsaSsaPkcs1Parameters) this.a.get()).getModulusSizeBits();
            if (iBitLength != modulusSizeBits) {
                throw new GeneralSecurityException(b2.l(iBitLength, "Got modulus size ", ", but parameters requires modulus size ", modulusSizeBits));
            }
            if (((JwtRsaSsaPkcs1Parameters) this.a.get()).hasIdRequirement() && !this.c.isPresent()) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!((JwtRsaSsaPkcs1Parameters) this.a.get()).hasIdRequirement() && this.c.isPresent()) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters = (JwtRsaSsaPkcs1Parameters) this.a.get();
            BigInteger bigInteger = (BigInteger) this.b.get();
            Optional optional = this.c;
            if (((JwtRsaSsaPkcs1Parameters) this.a.get()).getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID)) {
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy BASE64_ENCODED_KEY_ID");
                    return null;
                }
                optionalEmpty = Optional.of(Base64.urlSafeEncode(ByteBuffer.allocate(4).putInt(((Integer) this.c.get()).intValue()).array()));
            } else if (((JwtRsaSsaPkcs1Parameters) this.a.get()).getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.CUSTOM)) {
                if (!this.d.isPresent()) {
                    p5.j("customKid needs to be set for KidStrategy CUSTOM");
                    return null;
                }
                optionalEmpty = this.d;
            } else {
                if (!((JwtRsaSsaPkcs1Parameters) this.a.get()).getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED)) {
                    my1.k("Unknown kid strategy");
                    return null;
                }
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy IGNORED");
                    return null;
                }
                optionalEmpty = Optional.empty();
            }
            return new JwtRsaSsaPkcs1PublicKey(jwtRsaSsaPkcs1Parameters, bigInteger, optional, optionalEmpty);
        }

        public Builder setCustomKid(String str) {
            this.d = Optional.of(str);
            return this;
        }

        public Builder setIdRequirement(Integer num) {
            this.c = Optional.of(num);
            return this;
        }

        public Builder setModulus(BigInteger bigInteger) {
            this.b = Optional.of(bigInteger);
            return this;
        }

        public Builder setParameters(JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters) {
            this.a = Optional.of(jwtRsaSsaPkcs1Parameters);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
