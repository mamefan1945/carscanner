package defpackage;

import androidx.car.app.HostCall;
import androidx.car.app.constraints.IConstraintHost;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesEaxKey;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.aead.ChaCha20Poly1305Key;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.internal.ChaCha20Poly1305Jce;
import com.google.crypto.tink.aead.internal.XChaCha20Poly1305Jce;
import com.google.crypto.tink.aead.subtle.AesGcmSiv;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.hybrid.EciesPrivateKey;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.HpkePrivateKey;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.hybrid.internal.HpkeDecrypt;
import com.google.crypto.tink.hybrid.internal.HpkeEncrypt;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.internal.ChunkedAesCmacImpl;
import com.google.crypto.tink.prf.AesCmacPrfKey;
import com.google.crypto.tink.prf.HkdfPrfKey;
import com.google.crypto.tink.prf.HkdfPrfParameters;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.internal.RsaSsaPkcs1VerifyConscrypt;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.subtle.AesCtrHmacStreaming;
import com.google.crypto.tink.subtle.AesEaxJce;
import com.google.crypto.tink.subtle.AesGcmHkdfStreaming;
import com.google.crypto.tink.subtle.AesGcmJce;
import com.google.crypto.tink.subtle.AesSiv;
import com.google.crypto.tink.subtle.ChaCha20Poly1305;
import com.google.crypto.tink.subtle.EcdsaSignJce;
import com.google.crypto.tink.subtle.EcdsaVerifyJce;
import com.google.crypto.tink.subtle.EciesAeadHkdfHybridDecrypt;
import com.google.crypto.tink.subtle.EciesAeadHkdfHybridEncrypt;
import com.google.crypto.tink.subtle.Ed25519Sign;
import com.google.crypto.tink.subtle.Ed25519Verify;
import com.google.crypto.tink.subtle.EncryptThenAuthenticate;
import com.google.crypto.tink.subtle.PrfAesCmac;
import com.google.crypto.tink.subtle.PrfHmacJce;
import com.google.crypto.tink.subtle.PrfMac;
import com.google.crypto.tink.subtle.RsaSsaPkcs1SignJce;
import com.google.crypto.tink.subtle.RsaSsaPkcs1VerifyJce;
import com.google.crypto.tink.subtle.RsaSsaPssSignJce;
import com.google.crypto.tink.subtle.RsaSsaPssVerifyJce;
import com.google.crypto.tink.subtle.XChaCha20Poly1305;
import com.google.crypto.tink.subtle.prf.HkdfStreamingPrf;
import com.google.crypto.tink.subtle.prf.PrfImpl;
import com.google.gson.JsonIOException;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class pq implements PrimitiveConstructor.PrimitiveConstructionFunction, HostCall {
    public final /* synthetic */ byte a;

    public /* synthetic */ pq(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj, String str) {
        throw new JsonIOException(str + ((Object) obj.toString()));
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) throws GeneralSecurityException {
        switch (this.a) {
            case 0:
                return EncryptThenAuthenticate.create((AesCtrHmacAeadKey) key);
            case 1:
                return AesGcmJce.create((AesGcmKey) key);
            case 2:
                return PrfHmacJce.create((HmacPrfKey) key);
            case 3:
                return EcdsaSignJce.create((EcdsaPrivateKey) key);
            case 4:
                return EcdsaVerifyJce.create((EcdsaPublicKey) key);
            case 5:
                RsaSsaPkcs1PrivateKey rsaSsaPkcs1PrivateKey = (RsaSsaPkcs1PrivateKey) key;
                if (rsaSsaPkcs1PrivateKey.getParameters().getModulusSizeBits() == 2048 || rsaSsaPkcs1PrivateKey.getParameters().getModulusSizeBits() == 3072) {
                    return RsaSsaPkcs1SignJce.create(rsaSsaPkcs1PrivateKey);
                }
                p5.j("Cannot create FIPS-compliant PublicKeySign: wrong RsaSsaPkcs1 key modulus size");
                return null;
            case 6:
                RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKey = (RsaSsaPkcs1PublicKey) key;
                if (rsaSsaPkcs1PublicKey.getParameters().getModulusSizeBits() == 2048 || rsaSsaPkcs1PublicKey.getParameters().getModulusSizeBits() == 3072) {
                    return RsaSsaPkcs1VerifyConscrypt.create(rsaSsaPkcs1PublicKey);
                }
                p5.j("Cannot create FIPS-compliant PublicKeyVerify: wrong RsaSsaPkcs1 key modulus size");
                return null;
            case 7:
                AesCmacKey aesCmacKey = (AesCmacKey) key;
                if (aesCmacKey.getParameters().getKeySizeBytes() == 32) {
                    return PrfMac.create(aesCmacKey);
                }
                p5.j("AesCmac key size is not 32 bytes");
                return null;
            case 8:
                return Ed25519Sign.create((Ed25519PrivateKey) key);
            case 9:
                return Ed25519Verify.create((Ed25519PublicKey) key);
            case 10:
                return RsaSsaPkcs1SignJce.create((RsaSsaPkcs1PrivateKey) key);
            case 11:
                return RsaSsaPkcs1VerifyJce.create((RsaSsaPkcs1PublicKey) key);
            case 12:
                return RsaSsaPssSignJce.create((RsaSsaPssPrivateKey) key);
            case 13:
                return RsaSsaPssVerifyJce.create((RsaSsaPssPublicKey) key);
            case 14:
                AesCmacKey aesCmacKey2 = (AesCmacKey) key;
                if (aesCmacKey2.getParameters().getKeySizeBytes() == 32) {
                    return new ChunkedAesCmacImpl(aesCmacKey2);
                }
                p5.j("AesCmac key size is not 32 bytes");
                return null;
            case 15:
                return AesEaxJce.create((AesEaxKey) key);
            case 16:
                return AesGcmSiv.create((AesGcmSivKey) key);
            case 17:
                ChaCha20Poly1305Key chaCha20Poly1305Key = (ChaCha20Poly1305Key) key;
                return ChaCha20Poly1305Jce.isSupported() ? ChaCha20Poly1305Jce.create(chaCha20Poly1305Key) : ChaCha20Poly1305.create(chaCha20Poly1305Key);
            case 18:
                AesSivKey aesSivKey = (AesSivKey) key;
                if (aesSivKey.getParameters().getKeySizeBytes() == 64) {
                    return AesSiv.create(aesSivKey);
                }
                throw new GeneralSecurityException("invalid key size: " + aesSivKey.getParameters().getKeySizeBytes() + ". Valid keys must have 64 bytes.");
            case 19:
                XChaCha20Poly1305Key xChaCha20Poly1305Key = (XChaCha20Poly1305Key) key;
                return XChaCha20Poly1305Jce.isSupported() ? XChaCha20Poly1305Jce.create(xChaCha20Poly1305Key) : XChaCha20Poly1305.create(xChaCha20Poly1305Key);
            case 20:
                return AesCtrHmacStreaming.create((AesCtrHmacStreamingKey) key);
            case 21:
                return AesGcmHkdfStreaming.create((AesGcmHkdfStreamingKey) key);
            case 22:
                return EciesAeadHkdfHybridEncrypt.create((EciesPublicKey) key);
            case 23:
                return EciesAeadHkdfHybridDecrypt.create((EciesPrivateKey) key);
            case 24:
                return HpkeEncrypt.create((HpkePublicKey) key);
            case 25:
                return HpkeDecrypt.create((HpkePrivateKey) key);
            case 26:
                AesCmacPrfKey aesCmacPrfKey = (AesCmacPrfKey) key;
                if (aesCmacPrfKey.getParameters().getKeySizeBytes() == 32) {
                    return PrfAesCmac.create(aesCmacPrfKey);
                }
                p5.j("Key size must be 32 bytes");
                return null;
            default:
                HkdfPrfKey hkdfPrfKey = (HkdfPrfKey) key;
                if (hkdfPrfKey.getParameters().getKeySizeBytes() < 32) {
                    p5.j("Key size must be at least 32");
                    return null;
                }
                if (hkdfPrfKey.getParameters().getHashType() == HkdfPrfParameters.HashType.SHA256 || hkdfPrfKey.getParameters().getHashType() == HkdfPrfParameters.HashType.SHA512) {
                    return PrfImpl.wrap(HkdfStreamingPrf.create(hkdfPrfKey));
                }
                p5.j("Hash type must be SHA256 or SHA512");
                return null;
        }
    }

    @Override // androidx.car.app.HostCall
    public Object dispatch(Object obj) {
        return Boolean.valueOf(((IConstraintHost) obj).isAppDrivenRefreshEnabled());
    }
}
