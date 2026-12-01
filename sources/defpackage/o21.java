package defpackage;

import kotlinx.atomicfu.TraceBase;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class o21 extends TraceBase {
    public final TraceBase a;
    public final String b;

    public o21(TraceBase traceBase, String str) {
        this.a = traceBase;
        this.b = str;
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2, Object obj3, Object obj4) {
        obj.getClass();
        obj2.getClass();
        obj3.getClass();
        obj4.getClass();
        StringBuilder sb = new StringBuilder();
        String str = this.b;
        sb.append(str);
        sb.append('.');
        sb.append(obj);
        this.a.append(sb.toString(), str + '.' + obj2, str + '.' + obj3, str + '.' + obj4);
    }

    public final String toString() {
        return this.a.toString();
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2) {
        obj.getClass();
        obj2.getClass();
        StringBuilder sb = new StringBuilder();
        String str = this.b;
        sb.append(str);
        sb.append('.');
        sb.append(obj);
        this.a.append(sb.toString(), str + '.' + obj2);
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2, Object obj3) {
        obj.getClass();
        obj2.getClass();
        obj3.getClass();
        StringBuilder sb = new StringBuilder();
        String str = this.b;
        sb.append(str);
        sb.append('.');
        sb.append(obj);
        this.a.append(sb.toString(), str + '.' + obj2, str + '.' + obj3);
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj) {
        obj.getClass();
        this.a.append(this.b + '.' + obj);
    }
}
