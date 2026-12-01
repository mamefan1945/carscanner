package androidx.room;

import java.lang.ref.WeakReference;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y extends InvalidationTracker.Observer {
    public final InvalidationTracker b;
    public final WeakReference c;

    public y(InvalidationTracker invalidationTracker, InvalidationTracker.Observer observer) {
        super(observer.a);
        this.b = invalidationTracker;
        this.c = new WeakReference(observer);
    }

    @Override // androidx.room.InvalidationTracker.Observer
    public final void onInvalidated(Set set) {
        set.getClass();
        InvalidationTracker.Observer observer = (InvalidationTracker.Observer) this.c.get();
        if (observer == null) {
            this.b.removeObserver(this);
        } else {
            observer.onInvalidated(set);
        }
    }
}
