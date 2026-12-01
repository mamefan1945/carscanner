package com.google.crypto.tink.jwt;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyStatus;
import com.google.crypto.tink.KeysetHandle;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.JsonParser;
import com.google.crypto.tink.subtle.Base64;
import com.google.crypto.tink.tinkkey.KeyAccess;
import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import defpackage.gi0;
import defpackage.kq0;
import defpackage.p5;
import java.io.IOException;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;
import java.util.Iterator;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwkSetConverter {
    private JwkSetConverter() {
    }

    public static byte[] a(BigInteger bigInteger) {
        return bigInteger.equals(BigInteger.ZERO) ? new byte[]{0} : BigIntegerEncoding.toUnsignedBigEndianBytes(bigInteger);
    }

    public static void b(JsonObject jsonObject, String str, String str2) throws GeneralSecurityException {
        String strC = c(jsonObject, str);
        if (strC.equals(str2)) {
            return;
        }
        throw new GeneralSecurityException("unexpected " + str + " value: " + strC);
    }

    public static String c(JsonObject jsonObject, String str) throws GeneralSecurityException {
        if (!jsonObject.has(str)) {
            throw new GeneralSecurityException(str.concat(" not found"));
        }
        if (jsonObject.get(str).isJsonPrimitive() && jsonObject.get(str).getAsJsonPrimitive().isString()) {
            return jsonObject.get(str).getAsString();
        }
        throw new GeneralSecurityException(str.concat(" is not a string"));
    }

    public static void d(JsonObject jsonObject) throws GeneralSecurityException {
        if (jsonObject.has("key_ops")) {
            if (!jsonObject.get("key_ops").isJsonArray()) {
                p5.j("key_ops is not an array");
                return;
            }
            JsonArray asJsonArray = jsonObject.get("key_ops").getAsJsonArray();
            if (asJsonArray.size() != 1) {
                p5.j("key_ops must contain exactly one element");
                return;
            }
            if (!asJsonArray.get(0).isJsonPrimitive() || !asJsonArray.get(0).getAsJsonPrimitive().isString()) {
                p5.j("key_ops is not a string");
            } else {
                if (asJsonArray.get(0).getAsString().equals("verify")) {
                    return;
                }
                throw new GeneralSecurityException("unexpected keyOps value: " + asJsonArray.get(0).getAsString());
            }
        }
    }

    @Deprecated
    public static String fromKeysetHandle(KeysetHandle keysetHandle, KeyAccess keyAccess) {
        return fromPublicKeysetHandle(keysetHandle);
    }

    public static String fromPublicKeysetHandle(KeysetHandle keysetHandle) throws GeneralSecurityException {
        String str;
        String str2;
        int i;
        KeysetHandle keysetHandleBuild = KeysetHandle.newBuilder(keysetHandle).build();
        JsonArray jsonArray = new JsonArray();
        for (int i2 = 0; i2 < keysetHandleBuild.size(); i2++) {
            KeysetHandle.Entry at = keysetHandleBuild.getAt(i2);
            if (at.getStatus() == KeyStatus.ENABLED) {
                Key key = at.getKey();
                if (key instanceof JwtEcdsaPublicKey) {
                    JwtEcdsaPublicKey jwtEcdsaPublicKey = (JwtEcdsaPublicKey) key;
                    JwtEcdsaParameters.Algorithm algorithm = jwtEcdsaPublicKey.getParameters().getAlgorithm();
                    if (algorithm.equals(JwtEcdsaParameters.Algorithm.ES256)) {
                        str = "ES256";
                        str2 = "P-256";
                        i = 32;
                    } else if (algorithm == JwtEcdsaParameters.Algorithm.ES384) {
                        str = "ES384";
                        str2 = "P-384";
                        i = 48;
                    } else {
                        if (algorithm != JwtEcdsaParameters.Algorithm.ES512) {
                            p5.j("unknown algorithm");
                            return null;
                        }
                        str = "ES512";
                        str2 = "P-521";
                        i = 66;
                    }
                    JsonObject jsonObject = new JsonObject();
                    jsonObject.addProperty("kty", "EC");
                    jsonObject.addProperty("crv", str2);
                    BigInteger affineX = jwtEcdsaPublicKey.getPublicPoint().getAffineX();
                    BigInteger affineY = jwtEcdsaPublicKey.getPublicPoint().getAffineY();
                    jsonObject.addProperty("x", Base64.urlSafeEncode(BigIntegerEncoding.toBigEndianBytesOfFixedLength(affineX, i)));
                    jsonObject.addProperty("y", Base64.urlSafeEncode(BigIntegerEncoding.toBigEndianBytesOfFixedLength(affineY, i)));
                    jsonObject.addProperty("use", "sig");
                    jsonObject.addProperty("alg", str);
                    JsonArray jsonArray2 = new JsonArray();
                    jsonArray2.add("verify");
                    jsonObject.add("key_ops", jsonArray2);
                    Optional<String> kid = jwtEcdsaPublicKey.getKid();
                    if (kid.isPresent()) {
                        jsonObject.addProperty("kid", (String) kid.get());
                    }
                    jsonArray.add(jsonObject);
                } else if (key instanceof JwtRsaSsaPkcs1PublicKey) {
                    JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey = (JwtRsaSsaPkcs1PublicKey) key;
                    String standardName = jwtRsaSsaPkcs1PublicKey.getParameters().getAlgorithm().getStandardName();
                    JsonObject jsonObject2 = new JsonObject();
                    jsonObject2.addProperty("kty", "RSA");
                    jsonObject2.addProperty("n", Base64.urlSafeEncode(a(jwtRsaSsaPkcs1PublicKey.getModulus())));
                    jsonObject2.addProperty("e", Base64.urlSafeEncode(a(jwtRsaSsaPkcs1PublicKey.getParameters().getPublicExponent())));
                    jsonObject2.addProperty("use", "sig");
                    jsonObject2.addProperty("alg", standardName);
                    JsonArray jsonArray3 = new JsonArray();
                    jsonArray3.add("verify");
                    jsonObject2.add("key_ops", jsonArray3);
                    Optional<String> kid2 = jwtRsaSsaPkcs1PublicKey.getKid();
                    if (kid2.isPresent()) {
                        jsonObject2.addProperty("kid", (String) kid2.get());
                    }
                    jsonArray.add(jsonObject2);
                } else {
                    if (!(key instanceof JwtRsaSsaPssPublicKey)) {
                        throw new GeneralSecurityException("unsupported key with parameters " + key.getParameters());
                    }
                    JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKey = (JwtRsaSsaPssPublicKey) key;
                    String standardName2 = jwtRsaSsaPssPublicKey.getParameters().getAlgorithm().getStandardName();
                    JsonObject jsonObject3 = new JsonObject();
                    jsonObject3.addProperty("kty", "RSA");
                    jsonObject3.addProperty("n", Base64.urlSafeEncode(a(jwtRsaSsaPssPublicKey.getModulus())));
                    jsonObject3.addProperty("e", Base64.urlSafeEncode(a(jwtRsaSsaPssPublicKey.getParameters().getPublicExponent())));
                    jsonObject3.addProperty("use", "sig");
                    jsonObject3.addProperty("alg", standardName2);
                    JsonArray jsonArray4 = new JsonArray();
                    jsonArray4.add("verify");
                    jsonObject3.add("key_ops", jsonArray4);
                    Optional<String> kid3 = jwtRsaSsaPssPublicKey.getKid();
                    if (kid3.isPresent()) {
                        jsonObject3.addProperty("kid", (String) kid3.get());
                    }
                    jsonArray.add(jsonObject3);
                }
            }
        }
        JsonObject jsonObject4 = new JsonObject();
        jsonObject4.add("keys", jsonArray);
        return jsonObject4.toString();
    }

    @Deprecated
    public static KeysetHandle toKeysetHandle(String str, KeyAccess keyAccess) {
        return toPublicKeysetHandle(str);
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:117:0x030a  */
    /* JADX WARN: Code duplicated, block: B:28:0x00b0 A[PHI: r21
  0x00b0: PHI (r21v12 java.lang.String) = (r21v8 java.lang.String), (r21v9 java.lang.String), (r21v10 java.lang.String), (r21v13 java.lang.String) binds: [B:38:0x00d7, B:34:0x00c9, B:30:0x00bb, B:27:0x00ae] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:73:0x01e0 A[PHI: r21
  0x01e0: PHI (r21v5 java.lang.String) = (r21v1 java.lang.String), (r21v2 java.lang.String), (r21v3 java.lang.String), (r21v6 java.lang.String) binds: [B:83:0x0207, B:79:0x01f9, B:75:0x01eb, B:72:0x01de] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:8:0x003d  */
    public static KeysetHandle toPublicKeysetHandle(String str) throws GeneralSecurityException {
        byte b;
        JwtEcdsaParameters.Algorithm algorithm;
        String str2;
        byte b2;
        JwtRsaSsaPssParameters.Algorithm algorithm2;
        String str3;
        byte b3;
        JwtRsaSsaPkcs1Parameters.Algorithm algorithm3;
        try {
            JsonObject asJsonObject = JsonParser.parse(str).getAsJsonObject();
            KeysetHandle.Builder builderNewBuilder = KeysetHandle.newBuilder();
            Iterator<JsonElement> it = asJsonObject.get("keys").getAsJsonArray().iterator();
            while (it.hasNext()) {
                JsonObject asJsonObject2 = it.next().getAsJsonObject();
                switch (c(asJsonObject2, "alg").substring(0, 2)) {
                    case "ES":
                        b = 0;
                        break;
                    case "PS":
                        b = 1;
                        break;
                    case "RS":
                        b = 2;
                        break;
                    default:
                        b = -1;
                        break;
                }
                Iterator<JsonElement> it2 = it;
                switch (b) {
                    case 0:
                        String strC = c(asJsonObject2, "alg");
                        strC.getClass();
                        switch (strC) {
                            case "ES256":
                                b(asJsonObject2, "crv", "P-256");
                                algorithm = JwtEcdsaParameters.Algorithm.ES256;
                                break;
                            case "ES384":
                                b(asJsonObject2, "crv", "P-384");
                                algorithm = JwtEcdsaParameters.Algorithm.ES384;
                                break;
                            case "ES512":
                                b(asJsonObject2, "crv", "P-521");
                                algorithm = JwtEcdsaParameters.Algorithm.ES512;
                                break;
                            default:
                                throw new GeneralSecurityException("Unknown Ecdsa Algorithm: " + c(asJsonObject2, "alg"));
                        }
                        if (asJsonObject2.has("d")) {
                            gi0.i("importing ECDSA private keys is not implemented");
                            return null;
                        }
                        b(asJsonObject2, "kty", "EC");
                        if (asJsonObject2.has("use")) {
                            b(asJsonObject2, "use", "sig");
                        }
                        d(asJsonObject2);
                        ECPoint eCPoint = new ECPoint(new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "x"))), new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "y"))));
                        builderNewBuilder.addEntry(KeysetHandle.importKey(asJsonObject2.has("kid") ? JwtEcdsaPublicKey.builder().setParameters(JwtEcdsaParameters.builder().setKidStrategy(JwtEcdsaParameters.KidStrategy.CUSTOM).setAlgorithm(algorithm).build()).setPublicPoint(eCPoint).setCustomKid(c(asJsonObject2, "kid")).build() : JwtEcdsaPublicKey.builder().setParameters(JwtEcdsaParameters.builder().setKidStrategy(JwtEcdsaParameters.KidStrategy.IGNORED).setAlgorithm(algorithm).build()).setPublicPoint(eCPoint).build()).withRandomId());
                        break;
                    case 1:
                        KeysetHandle.Builder builder = builderNewBuilder;
                        String strC2 = c(asJsonObject2, "alg");
                        strC2.getClass();
                        switch (strC2.hashCode()) {
                            case 76404080:
                                str2 = "kid";
                                if (!strC2.equals("PS256")) {
                                    b2 = -1;
                                } else {
                                    b2 = 0;
                                }
                                break;
                            case 76405132:
                                str2 = "kid";
                                if (!strC2.equals("PS384")) {
                                    b2 = -1;
                                } else {
                                    b2 = 1;
                                }
                                break;
                            case 76406835:
                                str2 = "kid";
                                if (!strC2.equals("PS512")) {
                                    b2 = -1;
                                } else {
                                    b2 = 2;
                                }
                                break;
                            default:
                                str2 = "kid";
                                b2 = -1;
                                break;
                        }
                        switch (b2) {
                            case 0:
                                algorithm2 = JwtRsaSsaPssParameters.Algorithm.PS256;
                                break;
                            case 1:
                                algorithm2 = JwtRsaSsaPssParameters.Algorithm.PS384;
                                break;
                            case 2:
                                algorithm2 = JwtRsaSsaPssParameters.Algorithm.PS512;
                                break;
                            default:
                                throw new GeneralSecurityException("Unknown Rsa Algorithm: " + c(asJsonObject2, "alg"));
                        }
                        if (asJsonObject2.has("p") || asJsonObject2.has("q") || asJsonObject2.has("dq") || asJsonObject2.has("dq") || asJsonObject2.has("d") || asJsonObject2.has("qi")) {
                            gi0.i("importing RSA private keys is not implemented");
                            return null;
                        }
                        b(asJsonObject2, "kty", "RSA");
                        if (asJsonObject2.has("use")) {
                            b(asJsonObject2, "use", "sig");
                        }
                        d(asJsonObject2);
                        BigInteger bigInteger = new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "e")));
                        BigInteger bigInteger2 = new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "n")));
                        String str4 = str2;
                        JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKeyBuild = asJsonObject2.has(str4) ? JwtRsaSsaPssPublicKey.builder().setParameters(JwtRsaSsaPssParameters.builder().setModulusSizeBits(bigInteger2.bitLength()).setPublicExponent(bigInteger).setAlgorithm(algorithm2).setKidStrategy(JwtRsaSsaPssParameters.KidStrategy.CUSTOM).build()).setModulus(bigInteger2).setCustomKid(c(asJsonObject2, str4)).build() : JwtRsaSsaPssPublicKey.builder().setParameters(JwtRsaSsaPssParameters.builder().setModulusSizeBits(bigInteger2.bitLength()).setPublicExponent(bigInteger).setAlgorithm(algorithm2).setKidStrategy(JwtRsaSsaPssParameters.KidStrategy.IGNORED).build()).setModulus(bigInteger2).build();
                        builderNewBuilder = builder;
                        builderNewBuilder.addEntry(KeysetHandle.importKey(jwtRsaSsaPssPublicKeyBuild).withRandomId());
                        break;
                    case 2:
                        KeysetHandle.Builder builder2 = builderNewBuilder;
                        String strC3 = c(asJsonObject2, "alg");
                        strC3.getClass();
                        switch (strC3.hashCode()) {
                            case 78251122:
                                str3 = "kid";
                                if (!strC3.equals("RS256")) {
                                    b3 = -1;
                                } else {
                                    b3 = 0;
                                }
                                break;
                            case 78252174:
                                str3 = "kid";
                                if (!strC3.equals("RS384")) {
                                    b3 = -1;
                                } else {
                                    b3 = 1;
                                }
                                break;
                            case 78253877:
                                str3 = "kid";
                                if (!strC3.equals("RS512")) {
                                    b3 = -1;
                                } else {
                                    b3 = 2;
                                }
                                break;
                            default:
                                str3 = "kid";
                                b3 = -1;
                                break;
                        }
                        switch (b3) {
                            case 0:
                                algorithm3 = JwtRsaSsaPkcs1Parameters.Algorithm.RS256;
                                break;
                            case 1:
                                algorithm3 = JwtRsaSsaPkcs1Parameters.Algorithm.RS384;
                                break;
                            case 2:
                                algorithm3 = JwtRsaSsaPkcs1Parameters.Algorithm.RS512;
                                break;
                            default:
                                throw new GeneralSecurityException("Unknown Rsa Algorithm: " + c(asJsonObject2, "alg"));
                        }
                        if (asJsonObject2.has("p") || asJsonObject2.has("q") || asJsonObject2.has("dp") || asJsonObject2.has("dq") || asJsonObject2.has("d") || asJsonObject2.has("qi")) {
                            gi0.i("importing RSA private keys is not implemented");
                            return null;
                        }
                        b(asJsonObject2, "kty", "RSA");
                        if (asJsonObject2.has("use")) {
                            b(asJsonObject2, "use", "sig");
                        }
                        d(asJsonObject2);
                        BigInteger bigInteger3 = new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "e")));
                        BigInteger bigInteger4 = new BigInteger(1, Base64.urlSafeDecode(c(asJsonObject2, "n")));
                        String str5 = str3;
                        JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKeyBuild = asJsonObject2.has(str5) ? JwtRsaSsaPkcs1PublicKey.builder().setParameters(JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(bigInteger4.bitLength()).setPublicExponent(bigInteger3).setAlgorithm(algorithm3).setKidStrategy(JwtRsaSsaPkcs1Parameters.KidStrategy.CUSTOM).build()).setModulus(bigInteger4).setCustomKid(c(asJsonObject2, str5)).build() : JwtRsaSsaPkcs1PublicKey.builder().setParameters(JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(bigInteger4.bitLength()).setPublicExponent(bigInteger3).setAlgorithm(algorithm3).setKidStrategy(JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED).build()).setModulus(bigInteger4).build();
                        builderNewBuilder = builder2;
                        builderNewBuilder.addEntry(KeysetHandle.importKey(jwtRsaSsaPkcs1PublicKeyBuild).withRandomId());
                        break;
                    default:
                        throw new GeneralSecurityException("unexpected alg value: " + c(asJsonObject2, "alg"));
                }
                it = it2;
            }
            if (builderNewBuilder.size() > 0) {
                builderNewBuilder.getAt(0).makePrimary();
                return builderNewBuilder.build();
            }
            p5.j("empty keyset");
            return null;
        } catch (IOException | IllegalStateException e) {
            kq0.m("JWK set is invalid JSON", e);
            return null;
        }
    }
}
