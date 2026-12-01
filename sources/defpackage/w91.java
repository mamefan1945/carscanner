package defpackage;

import android.util.ArrayMap;
import androidx.window.embedding.o;
import androidx.window.extensions.embedding.ActivityStack;
import java.util.ArrayList;
import java.util.List;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w91 extends tq0 implements Function1 {
    public final /* synthetic */ o b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public w91(o oVar) {
        super(1);
        this.b = oVar;
    }

    public final void b(List list) {
        list.getClass();
        o oVar = this.b;
        ReentrantLock reentrantLock = oVar.c;
        reentrantLock.lock();
        try {
            ArrayMap arrayMap = oVar.g;
            Set setKeySet = arrayMap.keySet();
            setKeySet.getClass();
            arrayMap.clear();
            List<ActivityStack> listD = o.d(list);
            ArrayList arrayList = new ArrayList(wo.z(listD, 10));
            for (ActivityStack activityStack : listD) {
                String tag = activityStack.getTag();
                tag.getClass();
                arrayList.add(new z91(tag, activityStack));
            }
            wv0.C(arrayMap, arrayList);
            oVar.c(setKeySet);
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // kotlin.jvm.functions.Function1
    public final /* bridge */ /* synthetic */ Object invoke(Object obj) {
        b((List) obj);
        return w82.INSTANCE;
    }
}
