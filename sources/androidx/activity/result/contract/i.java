package androidx.activity.result.contract;

import android.content.Context;
import android.content.Intent;
import androidx.core.content.ContextCompat;
import defpackage.g3;
import defpackage.nb;
import defpackage.wo;
import defpackage.wv0;
import defpackage.z40;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends ActivityResultContract {
    public static final String ACTION_REQUEST_PERMISSIONS = "androidx.activity.result.contract.action.REQUEST_PERMISSIONS";
    public static final g3 Companion = new g3();
    public static final String EXTRA_PERMISSIONS = "androidx.activity.result.contract.extra.PERMISSIONS";
    public static final String EXTRA_PERMISSION_GRANT_RESULTS = "androidx.activity.result.contract.extra.PERMISSION_GRANT_RESULTS";

    @Override // androidx.activity.result.contract.ActivityResultContract
    public final Intent createIntent(Context context, Object obj) {
        String[] strArr = (String[]) obj;
        context.getClass();
        strArr.getClass();
        Companion.getClass();
        Intent intentPutExtra = new Intent(ACTION_REQUEST_PERMISSIONS).putExtra(EXTRA_PERMISSIONS, strArr);
        intentPutExtra.getClass();
        return intentPutExtra;
    }

    @Override // androidx.activity.result.contract.ActivityResultContract
    public final ActivityResultContract.SynchronousResult getSynchronousResult(Context context, Object obj) {
        String[] strArr = (String[]) obj;
        context.getClass();
        strArr.getClass();
        if (strArr.length == 0) {
            z40 z40Var = z40.INSTANCE;
            z40Var.getClass();
            return new ActivityResultContract.SynchronousResult(z40Var);
        }
        for (String str : strArr) {
            if (ContextCompat.checkSelfPermission(context, str) != 0) {
                return null;
            }
        }
        int iB = wv0.B(strArr.length);
        if (iB < 16) {
            iB = 16;
        }
        LinkedHashMap linkedHashMap = new LinkedHashMap(iB);
        for (String str2 : strArr) {
            linkedHashMap.put(str2, Boolean.TRUE);
        }
        return new ActivityResultContract.SynchronousResult(linkedHashMap);
    }

    @Override // androidx.activity.result.contract.ActivityResultContract
    public final Object parseResult(int i, Intent intent) {
        if (i != -1) {
            z40 z40Var = z40.INSTANCE;
            z40Var.getClass();
            return z40Var;
        }
        if (intent == null) {
            z40 z40Var2 = z40.INSTANCE;
            z40Var2.getClass();
            return z40Var2;
        }
        String[] stringArrayExtra = intent.getStringArrayExtra(EXTRA_PERMISSIONS);
        int[] intArrayExtra = intent.getIntArrayExtra(EXTRA_PERMISSION_GRANT_RESULTS);
        if (intArrayExtra == null || stringArrayExtra == null) {
            z40 z40Var3 = z40.INSTANCE;
            z40Var3.getClass();
            return z40Var3;
        }
        ArrayList arrayList = new ArrayList(intArrayExtra.length);
        for (int i2 : intArrayExtra) {
            arrayList.add(Boolean.valueOf(i2 == 0));
        }
        ArrayList arrayListF = nb.F(stringArrayExtra);
        Iterator it = arrayListF.iterator();
        Iterator it2 = arrayList.iterator();
        ArrayList arrayList2 = new ArrayList(Math.min(wo.z(arrayListF, 10), wo.z(arrayList, 10)));
        while (it.hasNext() && it2.hasNext()) {
            arrayList2.add(new z91(it.next(), it2.next()));
        }
        return wv0.D(arrayList2);
    }
}
