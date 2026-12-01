package defpackage;

import java.util.Iterator;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class pb implements Iterable, KMappedMarker {
    public final /* synthetic */ byte a;
    public final Object b;

    public /* synthetic */ pb(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // java.lang.Iterable
    public final Iterator iterator() {
        byte b = this.a;
        byte b2 = 1;
        Object obj = this.b;
        switch (b) {
            case 0:
                return new v((Object[]) obj, b2);
            case 1:
                return new v(new v((Object[]) ((ob) obj).b, b2));
            case 2:
                return new yx((zx) obj);
            default:
                return new v((f60) obj);
        }
    }
}
