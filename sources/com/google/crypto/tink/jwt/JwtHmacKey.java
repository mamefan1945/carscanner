package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.subtle.Base64;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.my1;
import defpackage.p5;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Optional;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtHmacKey extends JwtMacKey {
    public final JwtHmacParameters a;
    public final SecretBytes b;
    public final Optional c;
    public final Optional d;

    public JwtHmacKey(JwtHmacParameters jwtHmacParameters, SecretBytes secretBytes, Optional optional, Optional optional2) {
        this.a = jwtHmacParameters;
        this.b = secretBytes;
        this.c = optional;
        this.d = optional2;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof JwtHmacKey)) {
            return false;
        }
        JwtHmacKey jwtHmacKey = (JwtHmacKey) key;
        return jwtHmacKey.a.equals(this.a) && jwtHmacKey.b.equalsSecretBytes(this.b) && jwtHmacKey.d.equals(this.d) && jwtHmacKey.c.equals(this.c);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return (Integer) this.c.orElse(null);
    }

    public SecretBytes getKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.jwt.JwtMacKey
    public Optional<String> getKid() {
        return this.d;
    }

    @Override // com.google.crypto.tink.jwt.JwtMacKey, com.google.crypto.tink.Key
    public JwtHmacParameters getParameters() {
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

        public JwtHmacKey build() throws GeneralSecurityException {
            Optional optionalEmpty;
            if (!this.a.isPresent()) {
                p5.j("Parameters are required");
                return null;
            }
            if (!this.b.isPresent()) {
                p5.j("KeyBytes are required");
                return null;
            }
            if (((JwtHmacParameters) this.a.get()).getKeySizeBytes() != ((SecretBytes) this.b.get()).size()) {
                p5.j("Key size mismatch");
                return null;
            }
            if (((JwtHmacParameters) this.a.get()).hasIdRequirement() && !this.c.isPresent()) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!((JwtHmacParameters) this.a.get()).hasIdRequirement() && this.c.isPresent()) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            JwtHmacParameters jwtHmacParameters = (JwtHmacParameters) this.a.get();
            SecretBytes secretBytes = (SecretBytes) this.b.get();
            Optional optional = this.c;
            if (((JwtHmacParameters) this.a.get()).getKidStrategy().equals(JwtHmacParameters.KidStrategy.BASE64_ENCODED_KEY_ID)) {
                byte[] bArrArray = ByteBuffer.allocate(4).putInt(((Integer) this.c.get()).intValue()).array();
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy BASE64_ENCODED_KEY_ID");
                    return null;
                }
                optionalEmpty = Optional.of(Base64.urlSafeEncode(bArrArray));
            } else if (((JwtHmacParameters) this.a.get()).getKidStrategy().equals(JwtHmacParameters.KidStrategy.CUSTOM)) {
                if (!this.d.isPresent()) {
                    p5.j("customKid needs to be set for KidStrategy CUSTOM");
                    return null;
                }
                optionalEmpty = this.d;
            } else {
                if (!((JwtHmacParameters) this.a.get()).getKidStrategy().equals(JwtHmacParameters.KidStrategy.IGNORED)) {
                    my1.k("Unknown kid strategy");
                    return null;
                }
                if (this.d.isPresent()) {
                    p5.j("customKid must not be set for KidStrategy IGNORED");
                    return null;
                }
                optionalEmpty = Optional.empty();
            }
            return new JwtHmacKey(jwtHmacParameters, secretBytes, optional, optionalEmpty);
        }

        public Builder setCustomKid(String str) {
            this.d = Optional.of(str);
            return this;
        }

        public Builder setIdRequirement(int i) {
            this.c = Optional.of(Integer.valueOf(i));
            return this;
        }

        public Builder setKeyBytes(SecretBytes secretBytes) {
            this.b = Optional.of(secretBytes);
            return this;
        }

        public Builder setParameters(JwtHmacParameters jwtHmacParameters) {
            this.a = Optional.of(jwtHmacParameters);
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
