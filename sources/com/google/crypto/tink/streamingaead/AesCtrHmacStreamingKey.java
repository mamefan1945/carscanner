package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacStreamingKey extends StreamingAeadKey {
    public final AesCtrHmacStreamingParameters a;
    public final SecretBytes b;

    public AesCtrHmacStreamingKey(AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters, SecretBytes secretBytes) {
        this.a = aesCtrHmacStreamingParameters;
        this.b = secretBytes;
    }

    public static AesCtrHmacStreamingKey create(AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters, SecretBytes secretBytes) throws GeneralSecurityException {
        if (aesCtrHmacStreamingParameters.getKeySizeBytes() == secretBytes.size()) {
            return new AesCtrHmacStreamingKey(aesCtrHmacStreamingParameters, secretBytes);
        }
        p5.j("Key size mismatch");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof AesCtrHmacStreamingKey)) {
            return false;
        }
        AesCtrHmacStreamingKey aesCtrHmacStreamingKey = (AesCtrHmacStreamingKey) key;
        return aesCtrHmacStreamingKey.a.equals(this.a) && aesCtrHmacStreamingKey.b.equalsSecretBytes(this.b);
    }

    public SecretBytes getInitialKeyMaterial() {
        return this.b;
    }

    @Override // com.google.crypto.tink.streamingaead.StreamingAeadKey, com.google.crypto.tink.Key
    public AesCtrHmacStreamingParameters getParameters() {
        return this.a;
    }
}
