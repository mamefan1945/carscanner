package defpackage;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesCtrHmacAeadKeyManager;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.AesGcmKeyManager;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.aead.AesGcmSivKeyManager;
import com.google.crypto.tink.aead.AesGcmSivParameters;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.XChaCha20Poly1305KeyManager;
import com.google.crypto.tink.aead.XChaCha20Poly1305Parameters;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.daead.AesSivKeyManager;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.internal.MutableKeyDerivationRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacKeyManager;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.prf.HmacPrfKeyManager;
import com.google.crypto.tink.prf.HmacPrfParameters;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.Ed25519PrivateKeyManager;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKeyManager;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import com.google.crypto.tink.subtle.Ed25519Sign;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import java.io.InputStream;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class l4 implements MutableKeyDerivationRegistry.InsecureKeyCreator {
    public final /* synthetic */ byte a;

    public /* synthetic */ l4(byte b) {
        this.a = b;
    }

    @Override // com.google.crypto.tink.internal.MutableKeyDerivationRegistry.InsecureKeyCreator
    public final Key a(Parameters parameters, InputStream inputStream, Integer num, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        switch (this.a) {
            case 0:
                AesCtrHmacAeadParameters aesCtrHmacAeadParameters = (AesCtrHmacAeadParameters) parameters;
                PrimitiveConstructor primitiveConstructor = AesCtrHmacAeadKeyManager.a;
                return AesCtrHmacAeadKey.builder().setParameters(aesCtrHmacAeadParameters).setIdRequirement(num).setAesKeyBytes(Util.readIntoSecretBytes(inputStream, aesCtrHmacAeadParameters.getAesKeySizeBytes(), secretKeyAccess)).setHmacKeyBytes(Util.readIntoSecretBytes(inputStream, aesCtrHmacAeadParameters.getHmacKeySizeBytes(), secretKeyAccess)).build();
            case 1:
                AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters = (AesGcmHkdfStreamingParameters) parameters;
                PrimitiveConstructor primitiveConstructor2 = AesGcmHkdfStreamingKeyManager.a;
                return AesGcmHkdfStreamingKey.create(aesGcmHkdfStreamingParameters, Util.readIntoSecretBytes(inputStream, aesGcmHkdfStreamingParameters.getKeySizeBytes(), secretKeyAccess));
            case 2:
                AesGcmParameters aesGcmParameters = (AesGcmParameters) parameters;
                PrimitiveConstructor primitiveConstructor3 = AesGcmKeyManager.a;
                if (aesGcmParameters.getKeySizeBytes() != 24) {
                    return AesGcmKey.builder().setParameters(aesGcmParameters).setIdRequirement(num).setKeyBytes(Util.readIntoSecretBytes(inputStream, aesGcmParameters.getKeySizeBytes(), secretKeyAccess)).build();
                }
                p5.j("192 bit AES GCM Parameters are not valid");
                return null;
            case 3:
                AesGcmSivParameters aesGcmSivParameters = (AesGcmSivParameters) parameters;
                PrimitiveConstructor primitiveConstructor4 = AesGcmSivKeyManager.a;
                return AesGcmSivKey.builder().setParameters(aesGcmSivParameters).setIdRequirement(num).setKeyBytes(Util.readIntoSecretBytes(inputStream, aesGcmSivParameters.getKeySizeBytes(), secretKeyAccess)).build();
            case 4:
                AesSivParameters aesSivParameters = (AesSivParameters) parameters;
                AesSivKeyManager.a(aesSivParameters);
                return AesSivKey.builder().setParameters(aesSivParameters).setIdRequirement(num).setKeyBytes(Util.readIntoSecretBytes(inputStream, aesSivParameters.getKeySizeBytes(), secretKeyAccess)).build();
            case 5:
                PrimitiveConstructor primitiveConstructor5 = Ed25519PrivateKeyManager.a;
                Ed25519Sign.KeyPair keyPairNewKeyPairFromSeed = Ed25519Sign.KeyPair.newKeyPairFromSeed(Util.readIntoSecretBytes(inputStream, 32, secretKeyAccess).toByteArray(secretKeyAccess));
                return Ed25519PrivateKey.create(Ed25519PublicKey.create(((Ed25519Parameters) parameters).getVariant(), Bytes.copyFrom(keyPairNewKeyPairFromSeed.getPublicKey()), num), SecretBytes.copyFrom(keyPairNewKeyPairFromSeed.getPrivateKey(), secretKeyAccess));
            case 6:
                HmacParameters hmacParameters = (HmacParameters) parameters;
                PrimitiveConstructor primitiveConstructor6 = HmacKeyManager.a;
                return HmacKey.builder().setParameters(hmacParameters).setKeyBytes(Util.readIntoSecretBytes(inputStream, hmacParameters.getKeySizeBytes(), secretKeyAccess)).setIdRequirement(num).build();
            case 7:
                HmacPrfParameters hmacPrfParameters = (HmacPrfParameters) parameters;
                PrimitiveConstructor primitiveConstructor7 = HmacPrfKeyManager.a;
                return HmacPrfKey.builder().setParameters(hmacPrfParameters).setKeyBytes(Util.readIntoSecretBytes(inputStream, hmacPrfParameters.getKeySizeBytes(), secretKeyAccess)).build();
            default:
                PrimitiveConstructor primitiveConstructor8 = XChaCha20Poly1305KeyManager.a;
                return XChaCha20Poly1305Key.create(((XChaCha20Poly1305Parameters) parameters).getVariant(), Util.readIntoSecretBytes(inputStream, 32, secretKeyAccess), num);
        }
    }
}
