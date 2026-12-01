package defpackage;

import android.app.Activity;
import androidx.window.embedding.SplitInfo;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y70 {
    public final Activity a;
    public final r2 b;
    public ArrayList c;

    public y70(Activity activity, wa waVar, r2 r2Var) {
        this.a = activity;
        this.b = r2Var;
    }

    public final void a(List list) {
        list.getClass();
        ArrayList arrayList = new ArrayList();
        for (Object obj : list) {
            if (((SplitInfo) obj).contains(this.a)) {
                arrayList.add(obj);
            }
        }
        if (arrayList.equals(this.c)) {
            return;
        }
        this.c = arrayList;
        this.b.accept(arrayList);
    }
}
