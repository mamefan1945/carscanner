package defpackage;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.util.Preconditions;
import java.lang.ref.ReferenceQueue;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i2 extends WeakReference {
    public final Key a;
    public final boolean b;
    public Resource c;

    public i2(Key key, d60 d60Var, ReferenceQueue referenceQueue, boolean z) {
        super(d60Var, referenceQueue);
        this.a = (Key) Preconditions.checkNotNull(key);
        this.c = (d60Var.a && z) ? (Resource) Preconditions.checkNotNull(d60Var.c) : null;
        this.b = d60Var.a;
    }
}
