package defpackage;

import java.util.Iterator;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class uf0 implements Iterator, KMappedMarker {
    public Object a;
    public int b = -2;
    public final /* synthetic */ zx c;

    public uf0(zx zxVar) {
        this.c = zxVar;
    }

    public final void b() {
        Object objInvoke;
        int i = this.b;
        zx zxVar = this.c;
        if (i == -2) {
            objInvoke = ((Function0) zxVar.b).invoke();
        } else {
            Function1 function1 = (Function1) zxVar.c;
            Object obj = this.a;
            obj.getClass();
            objInvoke = function1.invoke(obj);
        }
        this.a = objInvoke;
        this.b = objInvoke == null ? 0 : 1;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        if (this.b < 0) {
            b();
        }
        return this.b == 1;
    }

    @Override // java.util.Iterator
    public final Object next() {
        if (this.b < 0) {
            b();
        }
        if (this.b == 0) {
            kq0.p();
            return null;
        }
        Object obj = this.a;
        obj.getClass();
        this.b = -1;
        return obj;
    }

    @Override // java.util.Iterator
    public final void remove() {
        throw new UnsupportedOperationException("Operation is not supported for read-only collection");
    }
}
