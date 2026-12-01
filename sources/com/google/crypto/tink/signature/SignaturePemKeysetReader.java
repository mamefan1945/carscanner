package com.google.crypto.tink.signature;

import com.google.crypto.tink.KeysetReader;
import com.google.crypto.tink.PemKeyType;
import com.google.crypto.tink.proto.EcdsaParams;
import com.google.crypto.tink.proto.EcdsaSignatureEncoding;
import com.google.crypto.tink.proto.EllipticCurveType;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyStatusType;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.proto.RsaSsaPkcs1Params;
import com.google.crypto.tink.proto.RsaSsaPssParams;
import com.google.crypto.tink.signature.internal.SigUtil;
import com.google.crypto.tink.subtle.Random;
import defpackage.cs;
import defpackage.gi0;
import defpackage.kq0;
import defpackage.ov1;
import defpackage.pv1;
import defpackage.v20;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.StringReader;
import java.security.Key;
import java.security.interfaces.ECPublicKey;
import java.security.interfaces.RSAPublicKey;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SignaturePemKeysetReader implements KeysetReader {
    public ArrayList a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final ArrayList a = new ArrayList();

        public Builder addPem(String str, PemKeyType pemKeyType) {
            pv1 pv1Var = new pv1();
            pv1Var.a = new BufferedReader(new StringReader(str));
            pv1Var.b = pemKeyType;
            this.a.add(pv1Var);
            return this;
        }

        public KeysetReader build() {
            SignaturePemKeysetReader signaturePemKeysetReader = new SignaturePemKeysetReader();
            signaturePemKeysetReader.a = this.a;
            return signaturePemKeysetReader;
        }
    }

    public static HashType a(PemKeyType pemKeyType) {
        int i = ov1.a[pemKeyType.hash.ordinal()];
        if (i == 1) {
            return HashType.SHA256;
        }
        if (i == 2) {
            return HashType.SHA384;
        }
        if (i == 3) {
            return HashType.SHA512;
        }
        cs.a(pemKeyType.hash.name(), "unsupported hash type: ");
        return null;
    }

    public static Keyset.Key b(BufferedReader bufferedReader, PemKeyType pemKeyType) throws IOException {
        EllipticCurveType ellipticCurveType;
        KeyData keyDataBuild;
        int i;
        Key key = pemKeyType.readKey(bufferedReader);
        if (key == null) {
            return null;
        }
        if (!(key instanceof RSAPublicKey)) {
            if (key instanceof ECPublicKey) {
                ECPublicKey eCPublicKey = (ECPublicKey) key;
                if (pemKeyType.algorithm.equals("ECDSA")) {
                    EcdsaParams.Builder hashType = EcdsaParams.newBuilder().setHashType(a(pemKeyType));
                    int i2 = pemKeyType.keySizeInBits;
                    if (i2 == 256) {
                        ellipticCurveType = EllipticCurveType.NIST_P256;
                    } else if (i2 == 384) {
                        ellipticCurveType = EllipticCurveType.NIST_P384;
                    } else {
                        if (i2 != 521) {
                            kq0.h(pemKeyType.keySizeInBits, "unsupported curve for key size: ");
                            return null;
                        }
                        ellipticCurveType = EllipticCurveType.NIST_P521;
                    }
                    keyDataBuild = KeyData.newBuilder().setTypeUrl(SignatureConfig.ECDSA_PUBLIC_KEY_TYPE_URL).setValue(com.google.crypto.tink.proto.EcdsaPublicKey.newBuilder().setVersion(0).setParams(hashType.setCurve(ellipticCurveType).setEncoding(EcdsaSignatureEncoding.DER).build()).setX(SigUtil.toUnsignedIntByteString(eCPublicKey.getW().getAffineX())).setY(SigUtil.toUnsignedIntByteString(eCPublicKey.getW().getAffineY())).build().toByteString()).setKeyMaterialType(KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC).build();
                } else {
                    v20.g(pemKeyType.algorithm, "unsupported EC signature algorithm: ");
                }
            }
            return null;
        }
        RSAPublicKey rSAPublicKey = (RSAPublicKey) key;
        if (pemKeyType.algorithm.equals("RSASSA-PKCS1-v1_5")) {
            keyDataBuild = KeyData.newBuilder().setTypeUrl(SignatureConfig.RSA_PKCS1_PUBLIC_KEY_TYPE_URL).setValue(com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey.newBuilder().setVersion(0).setParams(RsaSsaPkcs1Params.newBuilder().setHashType(a(pemKeyType)).build()).setE(SigUtil.toUnsignedIntByteString(rSAPublicKey.getPublicExponent())).setN(SigUtil.toUnsignedIntByteString(rSAPublicKey.getModulus())).build().toByteString()).setKeyMaterialType(KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC).build();
        } else {
            if (!pemKeyType.algorithm.equals("RSASSA-PSS")) {
                v20.g(pemKeyType.algorithm, "unsupported RSA signature algorithm: ");
                return null;
            }
            RsaSsaPssParams.Builder mgf1Hash = RsaSsaPssParams.newBuilder().setSigHash(a(pemKeyType)).setMgf1Hash(a(pemKeyType));
            int i3 = ov1.a[pemKeyType.hash.ordinal()];
            if (i3 == 1) {
                i = 32;
            } else if (i3 == 2) {
                i = 48;
            } else {
                if (i3 != 3) {
                    cs.a(pemKeyType.hash.name(), "unsupported hash type: ");
                    return null;
                }
                i = 64;
            }
            keyDataBuild = KeyData.newBuilder().setTypeUrl(SignatureConfig.RSA_PSS_PUBLIC_KEY_TYPE_URL).setValue(com.google.crypto.tink.proto.RsaSsaPssPublicKey.newBuilder().setVersion(0).setParams(mgf1Hash.setSaltLength(i).build()).setE(SigUtil.toUnsignedIntByteString(rSAPublicKey.getPublicExponent())).setN(SigUtil.toUnsignedIntByteString(rSAPublicKey.getModulus())).build().toByteString()).setKeyMaterialType(KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC).build();
        }
        return Keyset.Key.newBuilder().setKeyData(keyDataBuild).setStatus(KeyStatusType.ENABLED).setOutputPrefixType(OutputPrefixType.RAW).setKeyId(Random.randInt()).build();
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    @Override // com.google.crypto.tink.KeysetReader
    public Keyset read() throws IOException {
        Keyset.Builder builderNewBuilder = Keyset.newBuilder();
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            pv1 pv1Var = (pv1) obj;
            for (Keyset.Key keyB = b(pv1Var.a, pv1Var.b); keyB != null; keyB = b(pv1Var.a, pv1Var.b)) {
                builderNewBuilder.addKey(keyB);
            }
        }
        if (builderNewBuilder.getKeyCount() != 0) {
            builderNewBuilder.setPrimaryKeyId(builderNewBuilder.getKey(0).getKeyId());
            return builderNewBuilder.build();
        }
        gi0.l("cannot find any key");
        return null;
    }

    @Override // com.google.crypto.tink.KeysetReader
    public EncryptedKeyset readEncrypted() {
        throw new UnsupportedOperationException();
    }
}
