package androidx.fragment.app;

import android.util.Log;
import defpackage.ad0;
import defpackage.vd0;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x implements ad0 {
    public final /* synthetic */ FragmentManager a;

    public x(FragmentManager fragmentManager) {
        this.a = fragmentManager;
    }

    @Override // defpackage.ad0
    public final boolean a(ArrayList arrayList, ArrayList arrayList2) {
        ArrayList arrayList3;
        ArrayList arrayList4;
        boolean zN;
        FragmentManager fragmentManager = this.a;
        ArrayList arrayList5 = fragmentManager.o;
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "FragmentManager has the following pending actions inside of prepareBackStackState: " + fragmentManager.a);
        }
        int i = 0;
        if (fragmentManager.d.isEmpty()) {
            Log.i(FragmentManager.TAG, "Ignoring call to start back stack pop because the back stack is empty.");
            arrayList3 = arrayList;
            arrayList4 = arrayList2;
            zN = false;
        } else {
            ArrayList arrayList6 = fragmentManager.d;
            a aVar = (a) arrayList6.get(arrayList6.size() - 1);
            fragmentManager.h = aVar;
            ArrayList arrayList7 = aVar.c;
            int size = arrayList7.size();
            int i2 = 0;
            while (i2 < size) {
                Object obj = arrayList7.get(i2);
                i2++;
                Fragment fragment = ((vd0) obj).b;
                if (fragment != null) {
                    fragment.mTransitioning = true;
                }
            }
            arrayList3 = arrayList;
            arrayList4 = arrayList2;
            zN = fragmentManager.N(arrayList3, arrayList4, null, -1, 0);
        }
        if (!arrayList5.isEmpty() && arrayList3.size() > 0) {
            boolean zBooleanValue = ((Boolean) arrayList4.get(arrayList3.size() - 1)).booleanValue();
            LinkedHashSet linkedHashSet = new LinkedHashSet();
            int size2 = arrayList3.size();
            int i3 = 0;
            while (i3 < size2) {
                Object obj2 = arrayList3.get(i3);
                i3++;
                linkedHashSet.addAll(FragmentManager.E((a) obj2));
            }
            int size3 = arrayList5.size();
            while (i < size3) {
                Object obj3 = arrayList5.get(i);
                i++;
                FragmentManager.OnBackStackChangedListener onBackStackChangedListener = (FragmentManager.OnBackStackChangedListener) obj3;
                Iterator it = linkedHashSet.iterator();
                while (it.hasNext()) {
                    onBackStackChangedListener.onBackStackChangeStarted((Fragment) it.next(), zBooleanValue);
                }
            }
        }
        return zN;
    }
}
