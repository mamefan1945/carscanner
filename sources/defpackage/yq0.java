package defpackage;

import com.google.crypto.tink.shaded.protobuf.LazyField;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yq0 implements Iterator {
    public final /* synthetic */ byte a = 1;
    public Iterator b;

    public yq0(Iterator it) {
        this.b = it;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        switch (this.a) {
            case 0:
                break;
        }
        return this.b.hasNext();
    }

    @Override // java.util.Iterator
    public final Object next() {
        switch (this.a) {
            case 0:
                Map.Entry entry = (Map.Entry) this.b.next();
                if (!(entry.getValue() instanceof LazyField)) {
                    return entry;
                }
                xq0 xq0Var = new xq0();
                xq0Var.a = entry;
                return xq0Var;
            default:
                return (String) this.b.next();
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        switch (this.a) {
            case 0:
                this.b.remove();
                return;
            default:
                throw new UnsupportedOperationException();
        }
    }

    public /* synthetic */ yq0() {
    }
}
