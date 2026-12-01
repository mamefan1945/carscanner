package defpackage;

import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesEaxParameters;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.PredefinedAeadParameters;
import com.google.crypto.tink.aead.XAesGcmParameters;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.daead.PredefinedDeterministicAeadParameters;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.hybrid.PredefinedHybridParameters;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.AesCmacParameters;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.mac.PredefinedMacParameters;
import com.google.crypto.tink.prf.AesCmacPrfParameters;
import com.google.crypto.tink.prf.HkdfPrfParameters;
import com.google.crypto.tink.prf.HmacPrfParameters;
import com.google.crypto.tink.prf.PredefinedPrfParameters;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.PredefinedSignatureParameters;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class t31 implements TinkBugException.ThrowingSupplier {
    public final /* synthetic */ byte a;

    public static /* synthetic */ void a(Object obj, String str, Object obj2) {
        throw new IllegalStateException(str + obj + obj2);
    }

    public static /* synthetic */ void b(String str) {
        throw new RuntimeException(str);
    }

    public static /* synthetic */ void c(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalStateException((str + obj + obj2 + obj3).toString());
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static /* synthetic */ void d(String str, Object obj, Object obj2, Object obj3, int i) {
        throw new IllegalArgumentException((str + obj + obj2 + obj3 + ((char) i)).toString());
    }

    public static /* synthetic */ void e(String str, Object obj, Object obj2, Object obj3, Object obj4, Object obj5) {
        throw new IllegalArgumentException((str + obj + obj2 + obj3 + obj4 + obj5).toString());
    }

    public static /* synthetic */ void f(Object obj, String str, Object obj2) {
        throw new IllegalStateException((str + obj + obj2).toString());
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 6:
                AesGcmParameters aesGcmParameters = PredefinedAeadParameters.AES128_GCM;
                return AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.TINK).build();
            case 7:
                AesGcmParameters aesGcmParameters2 = PredefinedAeadParameters.AES128_GCM;
                return AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.TINK).build();
            case 8:
                AesGcmParameters aesGcmParameters3 = PredefinedAeadParameters.AES128_GCM;
                return AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.TINK).build();
            case 9:
                AesGcmParameters aesGcmParameters4 = PredefinedAeadParameters.AES128_GCM;
                return AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.TINK).build();
            case 10:
                AesGcmParameters aesGcmParameters5 = PredefinedAeadParameters.AES128_GCM;
                return AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.TINK).build();
            case 11:
                AesGcmParameters aesGcmParameters6 = PredefinedAeadParameters.AES128_GCM;
                return AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(32).setHmacKeySizeBytes(32).setTagSizeBytes(32).setIvSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.TINK).build();
            case 12:
                AesGcmParameters aesGcmParameters7 = PredefinedAeadParameters.AES128_GCM;
                return XAesGcmParameters.create(XAesGcmParameters.Variant.TINK, 12);
            case 13:
                AesGcmParameters aesGcmParameters8 = PredefinedAeadParameters.AES128_GCM;
                return XAesGcmParameters.create(XAesGcmParameters.Variant.NO_PREFIX, 12);
            case 14:
                AesGcmParameters aesGcmParameters9 = PredefinedAeadParameters.AES128_GCM;
                return XAesGcmParameters.create(XAesGcmParameters.Variant.NO_PREFIX, 8);
            case 15:
                AesSivParameters aesSivParameters = PredefinedDeterministicAeadParameters.AES256_SIV;
                return AesSivParameters.builder().setKeySizeBytes(64).setVariant(AesSivParameters.Variant.TINK).build();
            case 16:
                EciesParameters eciesParameters = PredefinedHybridParameters.ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM;
                return EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.UNCOMPRESSED).setVariant(EciesParameters.Variant.TINK).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build()).build();
            case 17:
                EciesParameters eciesParameters2 = PredefinedHybridParameters.ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM;
                return EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.COMPRESSED).setVariant(EciesParameters.Variant.NO_PREFIX).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build()).build();
            case 18:
                EciesParameters eciesParameters3 = PredefinedHybridParameters.ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM;
                return EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.UNCOMPRESSED).setVariant(EciesParameters.Variant.TINK).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.NO_PREFIX).build()).build();
            case 19:
                HmacParameters hmacParameters = PredefinedMacParameters.HMAC_SHA256_128BITTAG;
                return HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setVariant(HmacParameters.Variant.TINK).setHashType(HmacParameters.HashType.SHA256).build();
            case 20:
                HmacParameters hmacParameters2 = PredefinedMacParameters.HMAC_SHA256_128BITTAG;
                return HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(32).setVariant(HmacParameters.Variant.TINK).setHashType(HmacParameters.HashType.SHA256).build();
            case 21:
                HmacParameters hmacParameters3 = PredefinedMacParameters.HMAC_SHA256_128BITTAG;
                return HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(32).setVariant(HmacParameters.Variant.TINK).setHashType(HmacParameters.HashType.SHA512).build();
            case 22:
                HmacParameters hmacParameters4 = PredefinedMacParameters.HMAC_SHA256_128BITTAG;
                return HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(64).setVariant(HmacParameters.Variant.TINK).setHashType(HmacParameters.HashType.SHA512).build();
            case 23:
                HmacParameters hmacParameters5 = PredefinedMacParameters.HMAC_SHA256_128BITTAG;
                return AesCmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesCmacParameters.Variant.TINK).build();
            case 24:
                HkdfPrfParameters hkdfPrfParameters = PredefinedPrfParameters.HKDF_SHA256;
                return HkdfPrfParameters.builder().setKeySizeBytes(32).setHashType(HkdfPrfParameters.HashType.SHA256).build();
            case 25:
                HkdfPrfParameters hkdfPrfParameters2 = PredefinedPrfParameters.HKDF_SHA256;
                return HmacPrfParameters.builder().setKeySizeBytes(32).setHashType(HmacPrfParameters.HashType.SHA256).build();
            case 26:
                HkdfPrfParameters hkdfPrfParameters3 = PredefinedPrfParameters.HKDF_SHA256;
                return HmacPrfParameters.builder().setKeySizeBytes(64).setHashType(HmacPrfParameters.HashType.SHA512).build();
            case 27:
                HkdfPrfParameters hkdfPrfParameters4 = PredefinedPrfParameters.HKDF_SHA256;
                return AesCmacPrfParameters.create(32);
            case 28:
                EcdsaParameters ecdsaParameters = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA256).setCurveType(EcdsaParameters.CurveType.NIST_P256).setSignatureEncoding(EcdsaParameters.SignatureEncoding.DER).setVariant(EcdsaParameters.Variant.TINK).build();
            default:
                EcdsaParameters ecdsaParameters2 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA512).setCurveType(EcdsaParameters.CurveType.NIST_P521).setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setVariant(EcdsaParameters.Variant.TINK).build();
        }
    }
}
