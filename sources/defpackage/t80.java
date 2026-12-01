package defpackage;

import android.util.Log;
import java.util.Arrays;
import java.util.Collection;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t80 extends ax1 {
    public final Object a;
    public final String b;
    public final String c;
    public final pa2 d;
    public final yg0 e;

    public t80(Object obj, String str, String str2, r6 r6Var, pa2 pa2Var) {
        Collection collectionAsList;
        this.a = obj;
        this.b = str;
        this.c = str2;
        this.d = pa2Var;
        yg0 yg0Var = new yg0(str2 + " value: " + obj);
        StackTraceElement[] stackTrace = yg0Var.getStackTrace();
        stackTrace.getClass();
        int length = stackTrace.length + (-2);
        length = length < 0 ? 0 : length;
        if (length < 0) {
            p5.i(b2.k(length, "Requested element count ", " is less than zero."));
            throw null;
        }
        if (length == 0) {
            collectionAsList = y40.INSTANCE;
        } else {
            int length2 = stackTrace.length;
            if (length >= length2) {
                collectionAsList = nb.J(stackTrace);
            } else if (length == 1) {
                collectionAsList = vo.h(stackTrace[length2 - 1]);
            } else {
                collectionAsList = Arrays.asList(nb.B(stackTrace, length2 - length, length2));
                collectionAsList.getClass();
            }
        }
        yg0Var.setStackTrace((StackTraceElement[]) collectionAsList.toArray(new StackTraceElement[0]));
        this.e = yg0Var;
    }

    @Override // defpackage.ax1
    public final Object a() throws yg0 {
        int i = s80.$EnumSwitchMapping$0[this.d.ordinal()];
        if (i == 1) {
            throw this.e;
        }
        if (i != 2) {
            if (i == 3) {
                return null;
            }
            throw new tp();
        }
        Log.d(this.b, this.c + " value: " + this.a);
        return null;
    }
}
