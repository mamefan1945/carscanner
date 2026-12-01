package defpackage;

import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class g92 extends j92 {
    public final /* synthetic */ Method a;
    public final /* synthetic */ int b;

    public g92(int i, Method method) {
        this.a = method;
        this.b = i;
    }

    @Override // defpackage.j92
    public final Object a(Class cls) {
        String strA = es.a(cls);
        if (strA == null) {
            return this.a.invoke(null, cls, Integer.valueOf(this.b));
        }
        gi0.a("UnsafeAllocator is used for non-instantiable type: ".concat(strA));
        return null;
    }
}
