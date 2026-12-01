package defpackage;

import com.google.crypto.tink.internal.Ed25519;
import com.google.crypto.tink.internal.Field25519;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y20 {
    public final ao a;
    public final long[] b;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public y20(byte b) {
        this(new ao((byte) 1), new long[10]);
        switch (b) {
            case 1:
                break;
            default:
                y20 y20Var = Ed25519.b;
                this.a = new ao(y20Var.a);
                this.b = Arrays.copyOf(y20Var.b, 10);
                break;
        }
    }

    public static void a(y20 y20Var, y20 y20Var2) {
        ao aoVar = y20Var.a;
        long[] jArr = (long[]) aoVar.b;
        ao aoVar2 = y20Var2.a;
        long[] jArr2 = (long[]) aoVar2.b;
        long[] jArr3 = y20Var2.b;
        Field25519.c(jArr, jArr2, jArr3);
        long[] jArr4 = (long[]) aoVar.c;
        long[] jArr5 = (long[]) aoVar2.c;
        long[] jArr6 = (long[]) aoVar2.d;
        Field25519.c(jArr4, jArr5, jArr6);
        Field25519.c((long[]) aoVar.d, jArr6, jArr3);
        Field25519.c(y20Var.b, (long[]) aoVar2.b, jArr5);
    }

    public y20(y20 y20Var) {
        this((byte) 1);
        a(this, y20Var);
    }

    public /* synthetic */ y20(ao aoVar, long[] jArr) {
        this.a = aoVar;
        this.b = jArr;
    }
}
