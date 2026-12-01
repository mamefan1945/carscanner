package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.subtle.X25519;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.aj0;
import defpackage.my1;
import defpackage.p5;
import defpackage.v20;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.spec.ECParameterSpec;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class HpkePrivateKey extends HybridPrivateKey {
    public final HpkePublicKey a;
    public final SecretBytes b;

    public HpkePrivateKey(HpkePublicKey hpkePublicKey, SecretBytes secretBytes) {
        this.a = hpkePublicKey;
        this.b = secretBytes;
    }

    public static HpkePrivateKey create(HpkePublicKey hpkePublicKey, SecretBytes secretBytes) throws GeneralSecurityException {
        ECParameterSpec nistP521Params;
        if (hpkePublicKey == null) {
            p5.j("HPKE private key cannot be constructed without an HPKE public key");
            return null;
        }
        if (secretBytes == null) {
            p5.j("HPKE private key cannot be constructed without secret");
            return null;
        }
        aj0 aj0Var = hpkePublicKey.getParameters().a;
        int size = secretBytes.size();
        String str = "Encoded private key byte length for " + aj0Var + " must be %d, not " + size;
        aj0 aj0Var2 = aj0.DHKEM_P256_HKDF_SHA256;
        if (aj0Var == aj0Var2) {
            if (size != 32) {
                throw new GeneralSecurityException(String.format(str, 32));
            }
        } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            if (size != 48) {
                throw new GeneralSecurityException(String.format(str, 48));
            }
        } else if (aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            if (size != 66) {
                throw new GeneralSecurityException(String.format(str, 66));
            }
        } else {
            if (aj0Var != aj0.DHKEM_X25519_HKDF_SHA256) {
                my1.i(aj0Var, "Unable to validate private key length for ");
                return null;
            }
            if (size != 32) {
                throw new GeneralSecurityException(String.format(str, 32));
            }
        }
        aj0 aj0Var3 = hpkePublicKey.getParameters().a;
        byte[] byteArray = hpkePublicKey.getPublicKeyBytes().toByteArray();
        byte[] byteArray2 = secretBytes.toByteArray(InsecureSecretKeyAccess.get());
        if (aj0Var3 == aj0Var2 || aj0Var3 == aj0.DHKEM_P384_HKDF_SHA384 || aj0Var3 == aj0.DHKEM_P521_HKDF_SHA512) {
            if (aj0Var3 == aj0Var2) {
                nistP521Params = EllipticCurves.getNistP256Params();
            } else if (aj0Var3 == aj0.DHKEM_P384_HKDF_SHA384) {
                nistP521Params = EllipticCurves.getNistP384Params();
            } else {
                if (aj0Var3 != aj0.DHKEM_P521_HKDF_SHA512) {
                    v20.k(aj0Var3, "Unable to determine NIST curve params for ");
                    return null;
                }
                nistP521Params = EllipticCurves.getNistP521Params();
            }
            BigInteger order = nistP521Params.getOrder();
            BigInteger bigIntegerFromUnsignedBigEndianBytes = BigIntegerEncoding.fromUnsignedBigEndianBytes(byteArray2);
            if (bigIntegerFromUnsignedBigEndianBytes.signum() <= 0 || bigIntegerFromUnsignedBigEndianBytes.compareTo(order) >= 0) {
                p5.j("Invalid private key.");
                return null;
            }
            if (!EllipticCurvesUtil.multiplyByGenerator(bigIntegerFromUnsignedBigEndianBytes, nistP521Params).equals(EllipticCurves.pointDecode(nistP521Params.getCurve(), EllipticCurves.PointFormatType.UNCOMPRESSED, byteArray))) {
                p5.j("Invalid private key for public key.");
                return null;
            }
        } else {
            if (aj0Var3 != aj0.DHKEM_X25519_HKDF_SHA256) {
                v20.k(aj0Var3, "Unable to validate key pair for ");
                return null;
            }
            if (!Arrays.equals(X25519.publicFromPrivate(byteArray2), byteArray)) {
                p5.j("Invalid private key for public key.");
                return null;
            }
        }
        return new HpkePrivateKey(hpkePublicKey, secretBytes);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof HpkePrivateKey)) {
            return false;
        }
        HpkePrivateKey hpkePrivateKey = (HpkePrivateKey) key;
        return this.a.equalsKey(hpkePrivateKey.a) && this.b.equalsSecretBytes(hpkePrivateKey.b);
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.Key
    public final Parameters getParameters() {
        return this.a.getParameters();
    }

    public SecretBytes getPrivateKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.PrivateKey
    public HpkePublicKey getPublicKey() {
        return this.a;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.Key
    public final HybridParameters getParameters() {
        return this.a.getParameters();
    }
}
