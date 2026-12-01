package defpackage;

import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fa2 extends ax1 {
    public final Object a;
    public final String b;
    public final pa2 c;
    public final r6 d;

    public fa2(Object obj, String str, pa2 pa2Var, r6 r6Var) {
        this.a = obj;
        this.b = str;
        this.c = pa2Var;
        this.d = r6Var;
    }

    @Override // defpackage.ax1
    public final Object a() {
        return this.a;
    }

    @Override // defpackage.ax1
    public final ax1 b(String str, Function1 function1) {
        function1.getClass();
        Object obj = this.a;
        if (((Boolean) function1.invoke(obj)).booleanValue()) {
            return this;
        }
        return new t80(obj, this.b, str, this.d, this.c);
    }
}
