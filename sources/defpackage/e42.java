package defpackage;

import java.util.concurrent.atomic.AtomicInteger;
import kotlinx.atomicfu.TraceBase;
import kotlinx.atomicfu.TraceFormat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class e42 extends TraceBase {
    public final TraceFormat a;
    public final int b;
    public final int c;
    public final Object[] d;
    public final AtomicInteger e;

    public e42(int i, TraceFormat traceFormat) {
        this.a = traceFormat;
        if (i < 1) {
            jj1.h("Failed requirement.");
            throw null;
        }
        int iHighestOneBit = Integer.highestOneBit((i << 1) - 1);
        this.b = iHighestOneBit;
        this.c = iHighestOneBit - 1;
        this.d = new Object[iHighestOneBit];
        this.e = new AtomicInteger(0);
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2, Object obj3, Object obj4) {
        obj.getClass();
        obj2.getClass();
        obj3.getClass();
        obj4.getClass();
        int andAdd = this.e.getAndAdd(4);
        int i = this.c;
        Object[] objArr = this.d;
        objArr[andAdd & i] = obj;
        objArr[(andAdd + 1) & i] = obj2;
        objArr[(andAdd + 2) & i] = obj3;
        objArr[(andAdd + 3) & i] = obj4;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        int i = this.e.get();
        int i2 = this.c;
        int i3 = i & i2;
        int i4 = 0;
        int i5 = this.b;
        int i6 = i > i5 ? i - i5 : 0;
        int i7 = i3;
        do {
            Object obj = this.d[i7];
            if (obj != null) {
                int i8 = i4 + 1;
                if (i4 > 0) {
                    sb.append('\n');
                }
                sb.append(this.a.format(i6, obj));
                i6++;
                i4 = i8;
            }
            i7 = (i7 + 1) & i2;
        } while (i7 != i3);
        return sb.toString();
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2) {
        obj.getClass();
        obj2.getClass();
        int andAdd = this.e.getAndAdd(2);
        int i = this.c;
        Object[] objArr = this.d;
        objArr[andAdd & i] = obj;
        objArr[(andAdd + 1) & i] = obj2;
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj, Object obj2, Object obj3) {
        obj.getClass();
        obj2.getClass();
        obj3.getClass();
        int andAdd = this.e.getAndAdd(3);
        int i = this.c;
        Object[] objArr = this.d;
        objArr[andAdd & i] = obj;
        objArr[(andAdd + 1) & i] = obj2;
        objArr[(andAdd + 2) & i] = obj3;
    }

    @Override // kotlinx.atomicfu.TraceBase
    public final void append(Object obj) {
        obj.getClass();
        this.d[this.e.getAndIncrement() & this.c] = obj;
    }
}
