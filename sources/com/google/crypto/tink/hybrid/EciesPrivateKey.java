package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.subtle.X25519;
import com.google.crypto.tink.util.SecretBigInteger;
import com.google.crypto.tink.util.SecretBytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import defpackage.v20;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.spec.ECParameterSpec;
import java.security.spec.ECPoint;
import java.util.Arrays;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EciesPrivateKey extends HybridPrivateKey {
    public final EciesPublicKey a;
    public final SecretBigInteger b;
    public final SecretBytes c;

    public EciesPrivateKey(EciesPublicKey eciesPublicKey, SecretBigInteger secretBigInteger, SecretBytes secretBytes) {
        this.a = eciesPublicKey;
        this.b = secretBigInteger;
        this.c = secretBytes;
    }

    public static ECParameterSpec a(EciesParameters.CurveType curveType) {
        if (curveType == EciesParameters.CurveType.NIST_P256) {
            return EllipticCurves.getNistP256Params();
        }
        if (curveType == EciesParameters.CurveType.NIST_P384) {
            return EllipticCurves.getNistP384Params();
        }
        if (curveType == EciesParameters.CurveType.NIST_P521) {
            return EllipticCurves.getNistP521Params();
        }
        v20.k(curveType, "Unable to determine NIST curve type for ");
        return null;
    }

    public static EciesPrivateKey createForCurveX25519(EciesPublicKey eciesPublicKey, SecretBytes secretBytes) throws GeneralSecurityException {
        if (eciesPublicKey == null) {
            p5.j("ECIES private key cannot be constructed without an ECIES public key");
            return null;
        }
        if (eciesPublicKey.getX25519CurvePointBytes() == null) {
            p5.j("ECIES private key for X25519 curve cannot be constructed with NIST-curve public key");
            return null;
        }
        if (secretBytes == null) {
            p5.j("ECIES private key cannot be constructed without secret");
            return null;
        }
        byte[] byteArray = secretBytes.toByteArray(InsecureSecretKeyAccess.get());
        byte[] byteArray2 = eciesPublicKey.getX25519CurvePointBytes().toByteArray();
        if (byteArray.length != 32) {
            p5.j("Private key bytes length for X25519 curve must be 32");
            return null;
        }
        if (Arrays.equals(X25519.publicFromPrivate(byteArray), byteArray2)) {
            return new EciesPrivateKey(eciesPublicKey, null, secretBytes);
        }
        p5.j("Invalid private key for public key.");
        return null;
    }

    public static EciesPrivateKey createForNistCurve(EciesPublicKey eciesPublicKey, SecretBigInteger secretBigInteger) throws GeneralSecurityException {
        if (eciesPublicKey == null) {
            p5.j("ECIES private key cannot be constructed without an ECIES public key");
            return null;
        }
        if (eciesPublicKey.getNistCurvePoint() == null) {
            p5.j("ECIES private key for NIST curve cannot be constructed with X25519-curve public key");
            return null;
        }
        if (secretBigInteger == null) {
            p5.j("ECIES private key cannot be constructed without secret");
            return null;
        }
        BigInteger bigInteger = secretBigInteger.getBigInteger(InsecureSecretKeyAccess.get());
        ECPoint nistCurvePoint = eciesPublicKey.getNistCurvePoint();
        EciesParameters.CurveType curveType = eciesPublicKey.getParameters().getCurveType();
        BigInteger order = a(curveType).getOrder();
        if (bigInteger.signum() <= 0 || bigInteger.compareTo(order) >= 0) {
            p5.j("Invalid private value");
            return null;
        }
        if (EllipticCurvesUtil.multiplyByGenerator(bigInteger, a(curveType)).equals(nistCurvePoint)) {
            return new EciesPrivateKey(eciesPublicKey, secretBigInteger, null);
        }
        p5.j("Invalid private value");
        return null;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof EciesPrivateKey)) {
            return false;
        }
        EciesPrivateKey eciesPrivateKey = (EciesPrivateKey) key;
        SecretBytes secretBytes = eciesPrivateKey.c;
        if (!this.a.equalsKey(eciesPrivateKey.a)) {
            return false;
        }
        SecretBytes secretBytes2 = this.c;
        return (secretBytes2 == null && secretBytes == null) ? this.b.equalsSecretBigInteger(eciesPrivateKey.b) : secretBytes2.equalsSecretBytes(secretBytes);
    }

    @Nullable
    public SecretBigInteger getNistPrivateKeyValue() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.Key
    public final Parameters getParameters() {
        return this.a.getParameters();
    }

    @Nullable
    public SecretBytes getX25519PrivateKeyBytes() {
        return this.c;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.PrivateKey
    public EciesPublicKey getPublicKey() {
        return this.a;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPrivateKey, com.google.crypto.tink.Key
    public final HybridParameters getParameters() {
        return this.a.getParameters();
    }
}
