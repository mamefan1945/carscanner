package androidx.lifecycle;

import androidx.arch.core.internal.SafeIterableMap;
import defpackage.cs;
import defpackage.jj1;
import defpackage.mz0;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MediatorLiveData<T> extends MutableLiveData<T> {
    public final SafeIterableMap l;

    public MediatorLiveData() {
        this.l = new SafeIterableMap();
    }

    public <S> void addSource(LiveData<S> liveData, Observer<? super S> observer) {
        if (liveData == null) {
            cs.h("source cannot be null");
            return;
        }
        mz0 mz0Var = new mz0(liveData, observer);
        mz0 mz0Var2 = (mz0) this.l.putIfAbsent(liveData, mz0Var);
        if (mz0Var2 != null && mz0Var2.b != observer) {
            jj1.h("This source was already added with the different observer");
        } else if (mz0Var2 == null && hasActiveObservers()) {
            liveData.observeForever(mz0Var);
        }
    }

    @Override // androidx.lifecycle.LiveData
    public void onActive() {
        Iterator it = this.l.iterator();
        while (it.hasNext()) {
            mz0 mz0Var = (mz0) ((Map.Entry) it.next()).getValue();
            mz0Var.a.observeForever(mz0Var);
        }
    }

    @Override // androidx.lifecycle.LiveData
    public void onInactive() {
        Iterator it = this.l.iterator();
        while (it.hasNext()) {
            mz0 mz0Var = (mz0) ((Map.Entry) it.next()).getValue();
            mz0Var.a.removeObserver(mz0Var);
        }
    }

    public <S> void removeSource(LiveData<S> liveData) {
        mz0 mz0Var = (mz0) this.l.remove(liveData);
        if (mz0Var != null) {
            mz0Var.a.removeObserver(mz0Var);
        }
    }

    public MediatorLiveData(T t) {
        super(t);
        this.l = new SafeIterableMap();
    }
}
