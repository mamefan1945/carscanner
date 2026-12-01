package defpackage;

import androidx.arch.core.util.Function;
import androidx.lifecycle.MediatorLiveData;
import androidx.lifecycle.Observer;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mt0 implements Observer {
    public Object a = null;
    public final /* synthetic */ TaskExecutor b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Function d;
    public final /* synthetic */ MediatorLiveData e;

    public mt0(TaskExecutor taskExecutor, Object obj, Function function, MediatorLiveData mediatorLiveData) {
        this.b = taskExecutor;
        this.c = obj;
        this.d = function;
        this.e = mediatorLiveData;
    }

    @Override // androidx.lifecycle.Observer
    public final void onChanged(Object obj) {
        this.b.a(new w23(this, obj, (byte) 10, false));
    }
}
