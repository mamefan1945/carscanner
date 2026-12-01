package androidx.lifecycle;

import androidx.arch.core.util.Function;
import defpackage.hd0;
import defpackage.jd0;
import defpackage.kc;
import defpackage.mj1;
import defpackage.oj1;
import defpackage.q42;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Transformations {
    public static final <X> LiveData<X> distinctUntilChanged(LiveData<X> liveData) {
        MediatorLiveData mediatorLiveData;
        liveData.getClass();
        mj1 mj1Var = new mj1();
        mj1Var.element = true;
        if (liveData.isInitialized()) {
            mj1Var.element = false;
            mediatorLiveData = new MediatorLiveData(liveData.getValue());
        } else {
            mediatorLiveData = new MediatorLiveData();
        }
        mediatorLiveData.addSource(liveData, new jd0(new kc(mediatorLiveData, mj1Var, (byte) 9), (byte) 1));
        return mediatorLiveData;
    }

    public static final <X, Y> LiveData<Y> map(LiveData<X> liveData, Function1<X, Y> function1) {
        liveData.getClass();
        function1.getClass();
        MediatorLiveData mediatorLiveData = liveData.isInitialized() ? new MediatorLiveData(function1.invoke(liveData.getValue())) : new MediatorLiveData();
        mediatorLiveData.addSource(liveData, new jd0(new kc(mediatorLiveData, function1, (byte) 8), (byte) 1));
        return mediatorLiveData;
    }

    public static final <X, Y> LiveData<Y> switchMap(LiveData<X> liveData, Function1<X, LiveData<Y>> function1) {
        LiveData<Y> liveDataInvoke;
        liveData.getClass();
        function1.getClass();
        oj1 oj1Var = new oj1();
        MediatorLiveData mediatorLiveData = (liveData.isInitialized() && (liveDataInvoke = function1.invoke(liveData.getValue())) != null && liveDataInvoke.isInitialized()) ? new MediatorLiveData(liveDataInvoke.getValue()) : new MediatorLiveData();
        mediatorLiveData.addSource(liveData, new jd0(new hd0(function1, oj1Var, mediatorLiveData, (byte) 2), (byte) 1));
        return mediatorLiveData;
    }

    public static final /* synthetic */ LiveData map(LiveData liveData, Function function) {
        liveData.getClass();
        function.getClass();
        MediatorLiveData mediatorLiveData = new MediatorLiveData();
        mediatorLiveData.addSource(liveData, new jd0(new kc(mediatorLiveData, function, (byte) 10), (byte) 1));
        return mediatorLiveData;
    }

    public static final /* synthetic */ LiveData switchMap(LiveData liveData, Function function) {
        liveData.getClass();
        function.getClass();
        MediatorLiveData mediatorLiveData = new MediatorLiveData();
        mediatorLiveData.addSource(liveData, new q42(function, mediatorLiveData));
        return mediatorLiveData;
    }
}
