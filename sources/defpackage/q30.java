package defpackage;

import android.app.Activity;
import android.content.Intent;
import androidx.window.embedding.SplitPairFilter;
import java.util.Iterator;
import java.util.Set;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q30 extends tq0 implements Function2 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ Set c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ q30(Set set, byte b) {
        super(2);
        this.b = b;
        this.c = set;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        byte b = this.b;
        boolean z = true;
        Set set = this.c;
        switch (b) {
            case 0:
                Activity activity = (Activity) obj;
                Intent intent = (Intent) obj2;
                activity.getClass();
                intent.getClass();
                if (set == null || !set.isEmpty()) {
                    Iterator it = set.iterator();
                    while (it.hasNext()) {
                        if (((SplitPairFilter) it.next()).matchesActivityIntentPair(activity, intent)) {
                        }
                    }
                    z = false;
                } else {
                    z = false;
                }
                return Boolean.valueOf(z);
            default:
                Activity activity2 = (Activity) obj;
                Activity activity3 = (Activity) obj2;
                activity2.getClass();
                activity3.getClass();
                if (set == null || !set.isEmpty()) {
                    Iterator it2 = set.iterator();
                    while (it2.hasNext()) {
                        if (((SplitPairFilter) it2.next()).matchesActivityPair(activity2, activity3)) {
                        }
                    }
                    z = false;
                } else {
                    z = false;
                }
                return Boolean.valueOf(z);
        }
    }
}
