package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmHkdfStreamingKey extends StreamingAeadKey {
    public final AesGcmHkdfStreamingParameters a;
    public final SecretBytes b;

    public AesGcmHkdfStreamingKey(AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters, SecretBytes secretBytes) {
        this.a = aesGcmHkdfStreamingParameters;
        this.b = secretBytes;
    }

    public static AesGcmHkdfStreamingKey create(AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters, SecretBytes secretBytes) throws GeneralSecurityException {
        if (aesGcmHkdfStreamingParameters.getKeySizeBytes() == secretBytes.size()) {
            return new AesGcmHkdfStreamingKey(aesGcmHkdfStreamingParameters, secretBytes);
        }
        p5.j("Key size mismatch");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof AesGcmHkdfStreamingKey)) {
            return false;
        }
        AesGcmHkdfStreamingKey aesGcmHkdfStreamingKey = (AesGcmHkdfStreamingKey) key;
        return aesGcmHkdfStreamingKey.a.equals(this.a) && aesGcmHkdfStreamingKey.b.equalsSecretBytes(this.b);
    }

    public SecretBytes getInitialKeyMaterial() {
        return this.b;
    }

    @Override // com.google.crypto.tink.streamingaead.StreamingAeadKey, com.google.crypto.tink.Key
    public AesGcmHkdfStreamingParameters getParameters() {
        return this.a;
    }
}
