package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.c3;
import java.util.ArrayDeque;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kz {
    public final ArrayDeque a;

    public kz(byte b) {
        switch (b) {
            case 1:
                this.a = new ArrayDeque();
                break;
            default:
                this.a = new ArrayDeque();
                break;
        }
    }

    public void a(ByteString byteString) {
        if (!byteString.isBalanced()) {
            if (!(byteString instanceof c3)) {
                cs.a(byteString.getClass(), "Has a new type of ByteString been created? Found ");
                return;
            }
            c3 c3Var = (c3) byteString;
            a(c3Var.e);
            a(c3Var.f);
            return;
        }
        int iBinarySearch = Arrays.binarySearch(c3.i, byteString.size());
        if (iBinarySearch < 0) {
            iBinarySearch = (-(iBinarySearch + 1)) - 1;
        }
        int iK = c3.k(iBinarySearch + 1);
        ArrayDeque arrayDeque = this.a;
        if (arrayDeque.isEmpty() || ((ByteString) arrayDeque.peek()).size() >= iK) {
            arrayDeque.push(byteString);
            return;
        }
        int iK2 = c3.k(iBinarySearch);
        ByteString c3Var2 = (ByteString) arrayDeque.pop();
        while (!arrayDeque.isEmpty() && ((ByteString) arrayDeque.peek()).size() < iK2) {
            c3Var2 = new c3((ByteString) arrayDeque.pop(), c3Var2);
        }
        c3 c3Var3 = new c3(c3Var2, byteString);
        while (!arrayDeque.isEmpty()) {
            int iBinarySearch2 = Arrays.binarySearch(c3.i, c3Var3.d);
            if (iBinarySearch2 < 0) {
                iBinarySearch2 = (-(iBinarySearch2 + 1)) - 1;
            }
            if (((ByteString) arrayDeque.peek()).size() >= c3.k(iBinarySearch2 + 1)) {
                break;
            } else {
                c3Var3 = new c3((ByteString) arrayDeque.pop(), c3Var3);
            }
        }
        arrayDeque.push(c3Var3);
    }

    public jz b() {
        jz jzVar;
        synchronized (this.a) {
            jzVar = (jz) this.a.poll();
        }
        return jzVar == null ? new jz() : jzVar;
    }

    public void c(jz jzVar) {
        synchronized (this.a) {
            try {
                if (this.a.size() < 10) {
                    this.a.offer(jzVar);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
