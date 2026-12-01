package defpackage;

import android.app.Activity;
import android.content.Intent;
import androidx.window.embedding.ActivityFilter;
import java.util.Iterator;
import java.util.Set;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r30 extends tq0 implements Function1 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ Set c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ r30(Set set, byte b) {
        super(1);
        this.b = b;
        this.c = set;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.b;
        boolean z = true;
        Set set = this.c;
        switch (b) {
            case 0:
                Activity activity = (Activity) obj;
                activity.getClass();
                if (set == null || !set.isEmpty()) {
                    Iterator it = set.iterator();
                    while (it.hasNext()) {
                        if (((ActivityFilter) it.next()).matchesActivity(activity)) {
                        }
                    }
                    z = false;
                } else {
                    z = false;
                }
                return Boolean.valueOf(z);
            default:
                Intent intent = (Intent) obj;
                intent.getClass();
                if (set == null || !set.isEmpty()) {
                    Iterator it2 = set.iterator();
                    while (it2.hasNext()) {
                        if (((ActivityFilter) it2.next()).matchesIntent(intent)) {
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
