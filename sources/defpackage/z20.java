package defpackage;

import com.google.crypto.tink.internal.Field25519;
import java.lang.reflect.Array;
import java.math.BigInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class z20 {
    public static final long[] a;
    public static final long[] b;
    public static final long[] c;
    public static final w20[][] d;
    public static final w20[] e;
    public static final BigInteger f;
    public static final BigInteger g;
    public static final BigInteger h;

    static {
        BigInteger bigIntegerSubtract = BigInteger.valueOf(2L).pow(p11.ACTION_MASK).subtract(BigInteger.valueOf(19L));
        f = bigIntegerSubtract;
        BigInteger bigIntegerMod = BigInteger.valueOf(-121665L).multiply(BigInteger.valueOf(121666L).modInverse(bigIntegerSubtract)).mod(bigIntegerSubtract);
        g = bigIntegerMod;
        BigInteger bigIntegerMod2 = BigInteger.valueOf(2L).multiply(bigIntegerMod).mod(bigIntegerSubtract);
        h = bigIntegerMod2;
        BigInteger bigIntegerValueOf = BigInteger.valueOf(2L);
        BigInteger bigInteger = BigInteger.ONE;
        BigInteger bigIntegerModPow = bigIntegerValueOf.modPow(bigIntegerSubtract.subtract(bigInteger).divide(BigInteger.valueOf(4L)), bigIntegerSubtract);
        g9 g9Var = new g9((byte) 6, (boolean) (0 == true ? 1 : 0));
        BigInteger bigIntegerMod3 = BigInteger.valueOf(4L).multiply(BigInteger.valueOf(5L).modInverse(bigIntegerSubtract)).mod(bigIntegerSubtract);
        g9Var.c = bigIntegerMod3;
        BigInteger bigIntegerMultiply = bigIntegerMod3.pow(2).subtract(bigInteger).multiply(bigIntegerMod.multiply(bigIntegerMod3.pow(2)).add(bigInteger).modInverse(bigIntegerSubtract));
        BigInteger bigIntegerModPow2 = bigIntegerMultiply.modPow(bigIntegerSubtract.add(BigInteger.valueOf(3L)).divide(BigInteger.valueOf(8L)), bigIntegerSubtract);
        if (!bigIntegerModPow2.pow(2).subtract(bigIntegerMultiply).mod(bigIntegerSubtract).equals(BigInteger.ZERO)) {
            bigIntegerModPow2 = bigIntegerModPow2.multiply(bigIntegerModPow).mod(bigIntegerSubtract);
        }
        if (bigIntegerModPow2.testBit(0)) {
            bigIntegerModPow2 = bigIntegerSubtract.subtract(bigIntegerModPow2);
        }
        g9Var.b = bigIntegerModPow2;
        a = Field25519.a(c(bigIntegerMod));
        b = Field25519.a(c(bigIntegerMod2));
        c = Field25519.a(c(bigIntegerModPow));
        d = (w20[][]) Array.newInstance((Class<?>) w20.class, 32, 8);
        g9 g9VarA = g9Var;
        for (int i = 0; i < 32; i++) {
            g9 g9VarA2 = g9VarA;
            for (int i2 = 0; i2 < 8; i2++) {
                d[i][i2] = b(g9VarA2);
                g9VarA2 = a(g9VarA2, g9VarA);
            }
            for (int i3 = 0; i3 < 8; i3++) {
                g9VarA = a(g9VarA, g9VarA);
            }
        }
        g9 g9VarA3 = a(g9Var, g9Var);
        e = new w20[8];
        for (int i4 = 0; i4 < 8; i4++) {
            e[i4] = b(g9Var);
            g9Var = a(g9Var, g9VarA3);
        }
    }

    public static g9 a(g9 g9Var, g9 g9Var2) {
        g9 g9Var3 = new g9((byte) 6, false);
        BigInteger bigIntegerMultiply = g.multiply(((BigInteger) g9Var.b).multiply((BigInteger) g9Var2.b).multiply((BigInteger) g9Var.c).multiply((BigInteger) g9Var2.c));
        BigInteger bigInteger = f;
        BigInteger bigIntegerMod = bigIntegerMultiply.mod(bigInteger);
        BigInteger bigIntegerAdd = ((BigInteger) g9Var.b).multiply((BigInteger) g9Var2.c).add(((BigInteger) g9Var2.b).multiply((BigInteger) g9Var.c));
        BigInteger bigInteger2 = BigInteger.ONE;
        g9Var3.b = bigIntegerAdd.multiply(bigInteger2.add(bigIntegerMod).modInverse(bigInteger)).mod(bigInteger);
        g9Var3.c = ((BigInteger) g9Var.c).multiply((BigInteger) g9Var2.c).add(((BigInteger) g9Var.b).multiply((BigInteger) g9Var2.b)).multiply(bigInteger2.subtract(bigIntegerMod).modInverse(bigInteger)).mod(bigInteger);
        return g9Var3;
    }

    public static w20 b(g9 g9Var) {
        BigInteger bigIntegerAdd = ((BigInteger) g9Var.c).add((BigInteger) g9Var.b);
        BigInteger bigInteger = f;
        return new w20(Field25519.a(c(bigIntegerAdd.mod(bigInteger))), Field25519.a(c(((BigInteger) g9Var.c).subtract((BigInteger) g9Var.b).mod(bigInteger))), Field25519.a(c(h.multiply((BigInteger) g9Var.b).multiply((BigInteger) g9Var.c).mod(bigInteger))));
    }

    public static byte[] c(BigInteger bigInteger) {
        byte[] bArr = new byte[32];
        byte[] byteArray = bigInteger.toByteArray();
        System.arraycopy(byteArray, 0, bArr, 32 - byteArray.length, byteArray.length);
        for (int i = 0; i < 16; i++) {
            byte b2 = bArr[i];
            int i2 = 31 - i;
            bArr[i] = bArr[i2];
            bArr[i2] = b2;
        }
        return bArr;
    }
}
