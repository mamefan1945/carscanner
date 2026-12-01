package androidx.fragment.app;

import android.content.Context;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.core.app.SharedElementCallback;
import androidx.core.view.ViewCompat;
import defpackage.ap;
import defpackage.de0;
import defpackage.e8;
import defpackage.ib;
import defpackage.kc0;
import defpackage.mc0;
import defpackage.px;
import defpackage.uo;
import defpackage.uw1;
import defpackage.wd0;
import defpackage.ww1;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Iterator;
import java.util.ListIterator;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends g0 {
    public static void n(ib ibVar, View view) {
        String transitionName = ViewCompat.getTransitionName(view);
        if (transitionName != null) {
            ibVar.put(transitionName, view);
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            int childCount = viewGroup.getChildCount();
            for (int i = 0; i < childCount; i++) {
                View childAt = viewGroup.getChildAt(i);
                if (childAt.getVisibility() == 0) {
                    n(ibVar, childAt);
                }
            }
        }
    }

    @Override // androidx.fragment.app.g0
    public final void b(ArrayList arrayList, boolean z) {
        Object obj;
        Object objPrevious;
        int i;
        Object obj2;
        ArrayList arrayList2;
        ArrayList arrayList3;
        ArrayList arrayList4;
        String strB;
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Collecting Effects");
        }
        int size = arrayList.size();
        int i2 = 0;
        while (true) {
            if (i2 >= size) {
                obj = null;
                break;
            }
            obj = arrayList.get(i2);
            i2++;
            f0 f0Var = (f0) obj;
            uw1 uw1Var = ww1.Companion;
            View view = f0Var.c.mView;
            view.getClass();
            uw1Var.getClass();
            ww1 ww1VarA = uw1.a(view);
            ww1 ww1Var = ww1.VISIBLE;
            if (ww1VarA == ww1Var && f0Var.a != ww1Var) {
                break;
            }
        }
        f0 f0Var2 = (f0) obj;
        ListIterator listIterator = arrayList.listIterator(arrayList.size());
        while (true) {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
            f0 f0Var3 = (f0) objPrevious;
            uw1 uw1Var2 = ww1.Companion;
            View view2 = f0Var3.c.mView;
            view2.getClass();
            uw1Var2.getClass();
            ww1 ww1VarA2 = uw1.a(view2);
            ww1 ww1Var2 = ww1.VISIBLE;
            if (ww1VarA2 != ww1Var2 && f0Var3.a == ww1Var2) {
                break;
            }
        }
        f0 f0Var4 = (f0) objPrevious;
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Executing operations from " + f0Var2 + " to " + f0Var4);
        }
        ArrayList arrayList5 = new ArrayList();
        ArrayList arrayList6 = new ArrayList();
        Fragment fragment = ((f0) uo.M(arrayList)).c;
        int size2 = arrayList.size();
        int i3 = 0;
        while (i3 < size2) {
            Object obj3 = arrayList.get(i3);
            i3++;
            kc0 kc0Var = ((f0) obj3).c.mAnimationInfo;
            kc0 kc0Var2 = fragment.mAnimationInfo;
            kc0Var.b = kc0Var2.b;
            kc0Var.c = kc0Var2.c;
            kc0Var.d = kc0Var2.d;
            kc0Var.e = kc0Var2.e;
        }
        int size3 = arrayList.size();
        int i4 = 0;
        while (i4 < size3) {
            Object obj4 = arrayList.get(i4);
            i4++;
            f0 f0Var5 = (f0) obj4;
            arrayList5.add(new d(f0Var5, z));
            arrayList6.add(new px(f0Var5, z, !z ? f0Var5 != f0Var4 : f0Var5 != f0Var2));
            f0Var5.d.add(new e8((Object) this, (Object) f0Var5, (byte) 8));
        }
        ArrayList arrayList7 = new ArrayList();
        int size4 = arrayList6.size();
        int i5 = 0;
        while (i5 < size4) {
            Object obj5 = arrayList6.get(i5);
            i5++;
            if (!((px) obj5).a()) {
                arrayList7.add(obj5);
            }
        }
        ArrayList arrayList8 = new ArrayList();
        int size5 = arrayList7.size();
        int i6 = 0;
        while (i6 < size5) {
            Object obj6 = arrayList7.get(i6);
            i6++;
            if (((px) obj6).b() != null) {
                arrayList8.add(obj6);
            }
        }
        int size6 = arrayList8.size();
        int i7 = 0;
        de0 de0Var = null;
        while (i7 < size6) {
            Object obj7 = arrayList8.get(i7);
            i7++;
            px pxVar = (px) obj7;
            de0 de0VarB = pxVar.b();
            if (de0Var != null && de0VarB != de0Var) {
                StringBuilder sb = new StringBuilder("Mixing framework transitions and AndroidX transitions is not allowed. Fragment ");
                sb.append(pxVar.a.c);
                Object obj8 = pxVar.b;
                sb.append(" returned Transition ");
                sb.append(obj8);
                sb.append(" which uses a different Transition type than other Fragments.");
                throw new IllegalArgumentException(sb.toString().toString());
            }
            de0Var = de0VarB;
        }
        if (de0Var == null) {
            i = 2;
            arrayList3 = arrayList5;
        } else {
            ArrayList arrayList9 = new ArrayList();
            ArrayList arrayList10 = new ArrayList();
            ib ibVar = new ib(0);
            ArrayList<String> arrayList11 = new ArrayList<>();
            ArrayList<String> arrayList12 = new ArrayList<>();
            ib ibVar2 = new ib(0);
            ArrayList<String> arrayList13 = arrayList12;
            ib ibVar3 = new ib(0);
            int size7 = arrayList8.size();
            i = 2;
            int i8 = 0;
            loop10: while (true) {
                obj2 = null;
                while (true) {
                    if (i8 >= size7) {
                        break loop10;
                    }
                    Object obj9 = arrayList8.get(i8);
                    int i9 = i8 + 1;
                    arrayList9 = arrayList9;
                    Object obj10 = ((px) obj9).d;
                    if (obj10 == null || f0Var2 == null) {
                        arrayList4 = arrayList5;
                        arrayList5 = arrayList4;
                        size7 = size7;
                        de0Var = de0Var;
                        arrayList10 = arrayList10;
                        i8 = i9;
                        arrayList8 = arrayList8;
                    } else {
                        arrayList4 = arrayList5;
                        Fragment fragment2 = f0Var2.c;
                        if (f0Var4 != null) {
                            Fragment fragment3 = f0Var4.c;
                            Object objWrapTransitionInSet = de0Var.wrapTransitionInSet(de0Var.cloneTransition(obj10));
                            int i10 = size7;
                            ArrayList<String> sharedElementSourceNames = fragment3.getSharedElementSourceNames();
                            sharedElementSourceNames.getClass();
                            de0 de0Var2 = de0Var;
                            ArrayList<String> sharedElementSourceNames2 = fragment2.getSharedElementSourceNames();
                            sharedElementSourceNames2.getClass();
                            ArrayList arrayList14 = arrayList10;
                            ArrayList<String> sharedElementTargetNames = fragment2.getSharedElementTargetNames();
                            sharedElementTargetNames.getClass();
                            int size8 = sharedElementTargetNames.size();
                            int i11 = 0;
                            while (i11 < size8) {
                                int i12 = size8;
                                int iIndexOf = sharedElementSourceNames.indexOf(sharedElementTargetNames.get(i11));
                                if (iIndexOf != -1) {
                                    sharedElementSourceNames.set(iIndexOf, sharedElementSourceNames2.get(i11));
                                }
                                i11++;
                                size8 = i12;
                            }
                            ArrayList<String> sharedElementTargetNames2 = fragment3.getSharedElementTargetNames();
                            sharedElementTargetNames2.getClass();
                            z91 z91Var = !z ? new z91(fragment2.getExitTransitionCallback(), fragment3.getEnterTransitionCallback()) : new z91(fragment2.getEnterTransitionCallback(), fragment3.getExitTransitionCallback());
                            SharedElementCallback sharedElementCallback = (SharedElementCallback) z91Var.a;
                            SharedElementCallback sharedElementCallback2 = (SharedElementCallback) z91Var.b;
                            int size9 = sharedElementSourceNames.size();
                            int i13 = 0;
                            while (i13 < size9) {
                                String str = sharedElementSourceNames.get(i13);
                                str.getClass();
                                int i14 = size9;
                                String str2 = str;
                                String str3 = sharedElementTargetNames2.get(i13);
                                str3.getClass();
                                ibVar.put(str2, str3);
                                i13++;
                                size9 = i14;
                            }
                            if (FragmentManager.isLoggingEnabled(2)) {
                                Log.v(FragmentManager.TAG, ">>> entering view names <<<");
                                int i15 = 0;
                                for (int size10 = sharedElementTargetNames2.size(); i15 < size10; size10 = size10) {
                                    String str4 = sharedElementTargetNames2.get(i15);
                                    Log.v(FragmentManager.TAG, "Name: " + str4);
                                    i15++;
                                }
                                Log.v(FragmentManager.TAG, ">>> exiting view names <<<");
                                int i16 = 0;
                                for (int size11 = sharedElementSourceNames.size(); i16 < size11; size11 = size11) {
                                    String str5 = sharedElementSourceNames.get(i16);
                                    Log.v(FragmentManager.TAG, "Name: " + str5);
                                    i16++;
                                }
                            }
                            View view3 = fragment2.mView;
                            view3.getClass();
                            n(ibVar2, view3);
                            ibVar2.k(sharedElementSourceNames);
                            if (sharedElementCallback != null) {
                                if (FragmentManager.isLoggingEnabled(2)) {
                                    Log.v(FragmentManager.TAG, "Executing exit callback for operation " + f0Var2);
                                }
                                sharedElementCallback.onMapSharedElements(sharedElementSourceNames, ibVar2);
                                int size12 = sharedElementSourceNames.size() - 1;
                                if (size12 >= 0) {
                                    while (true) {
                                        int i17 = size12 - 1;
                                        String str6 = sharedElementSourceNames.get(size12);
                                        str6.getClass();
                                        String str7 = str6;
                                        View view4 = (View) ibVar2.get(str7);
                                        if (view4 == null) {
                                            ibVar.remove(str7);
                                        } else if (!str7.equals(ViewCompat.getTransitionName(view4))) {
                                            ibVar.put(ViewCompat.getTransitionName(view4), (String) ibVar.remove(str7));
                                        }
                                        if (i17 < 0) {
                                            break;
                                        } else {
                                            size12 = i17;
                                        }
                                    }
                                }
                            } else {
                                ibVar.k(ibVar2.keySet());
                            }
                            View view5 = fragment3.mView;
                            view5.getClass();
                            n(ibVar3, view5);
                            ibVar3.k(sharedElementTargetNames2);
                            ibVar3.k(ibVar.values());
                            if (sharedElementCallback2 != null) {
                                if (FragmentManager.isLoggingEnabled(2)) {
                                    Log.v(FragmentManager.TAG, "Executing enter callback for operation " + f0Var4);
                                }
                                sharedElementCallback2.onMapSharedElements(sharedElementTargetNames2, ibVar3);
                                int size13 = sharedElementTargetNames2.size() - 1;
                                if (size13 >= 0) {
                                    while (true) {
                                        int i18 = size13 - 1;
                                        String str8 = sharedElementTargetNames2.get(size13);
                                        str8.getClass();
                                        String str9 = str8;
                                        View view6 = (View) ibVar3.get(str9);
                                        if (view6 == null) {
                                            String strB2 = wd0.b(ibVar, str9);
                                            if (strB2 != null) {
                                                ibVar.remove(strB2);
                                            }
                                        } else if (!str9.equals(ViewCompat.getTransitionName(view6)) && (strB = wd0.b(ibVar, str9)) != null) {
                                            ibVar.put(strB, ViewCompat.getTransitionName(view6));
                                        }
                                        if (i18 < 0) {
                                            break;
                                        } else {
                                            size13 = i18;
                                        }
                                    }
                                }
                            } else {
                                wd0 wd0Var = wd0.INSTANCE;
                                for (int i19 = ibVar.c - 1; -1 < i19; i19--) {
                                    if (!ibVar3.containsKey((String) ibVar.h(i19))) {
                                        ibVar.g(i19);
                                    }
                                }
                            }
                            Set setKeySet = ibVar.keySet();
                            Iterator it = ibVar2.entrySet().iterator();
                            while (it.hasNext()) {
                                it.next();
                                if (!uo.E(setKeySet, ViewCompat.getTransitionName((View) ((Map.Entry) it).getValue()))) {
                                    it.remove();
                                }
                            }
                            Collection collectionValues = ibVar.values();
                            Iterator it2 = ibVar3.entrySet().iterator();
                            while (it2.hasNext()) {
                                it2.next();
                                if (!uo.E(collectionValues, ViewCompat.getTransitionName((View) ((Map.Entry) it2).getValue()))) {
                                    it2.remove();
                                }
                            }
                            if (ibVar.isEmpty()) {
                                Log.i(FragmentManager.TAG, "Ignoring shared elements transition " + objWrapTransitionInSet + " between " + f0Var2 + " and " + f0Var4 + " as there are no matching elements in both the entering and exiting fragment. In order to run a SharedElementTransition, both fragments involved must have the element.");
                                arrayList9.clear();
                                arrayList14.clear();
                                arrayList9 = arrayList9;
                                arrayList13 = sharedElementSourceNames;
                                arrayList11 = sharedElementTargetNames2;
                                arrayList5 = arrayList4;
                                size7 = i10;
                                de0Var = de0Var2;
                                arrayList10 = arrayList14;
                                i8 = i9;
                                arrayList8 = arrayList8;
                            } else {
                                obj2 = objWrapTransitionInSet;
                                arrayList13 = sharedElementSourceNames;
                                arrayList11 = sharedElementTargetNames2;
                                arrayList5 = arrayList4;
                                size7 = i10;
                                de0Var = de0Var2;
                                arrayList10 = arrayList14;
                                i8 = i9;
                                arrayList8 = arrayList8;
                            }
                        } else {
                            arrayList5 = arrayList4;
                            size7 = size7;
                            de0Var = de0Var;
                            arrayList10 = arrayList10;
                            i8 = i9;
                            arrayList8 = arrayList8;
                        }
                    }
                }
            }
            ArrayList arrayList15 = arrayList9;
            ArrayList arrayList16 = arrayList5;
            ArrayList arrayList17 = arrayList8;
            de0 de0Var3 = de0Var;
            ArrayList arrayList18 = arrayList10;
            if (obj2 == null) {
                if (!arrayList17.isEmpty()) {
                    int size14 = arrayList17.size();
                    int i20 = 0;
                    while (true) {
                        if (i20 < size14) {
                            arrayList2 = arrayList17;
                            Object obj11 = arrayList2.get(i20);
                            i20++;
                            if (((px) obj11).b == null) {
                                arrayList17 = arrayList2;
                            }
                        }
                    }
                }
                arrayList3 = arrayList16;
            } else {
                arrayList2 = arrayList17;
            }
            arrayList3 = arrayList16;
            g gVar = new g(arrayList2, f0Var2, f0Var4, de0Var3, obj2, arrayList15, arrayList18, ibVar, arrayList11, arrayList13, ibVar2, ibVar3, z);
            int size15 = arrayList2.size();
            int i21 = 0;
            while (i21 < size15) {
                Object obj12 = arrayList2.get(i21);
                i21++;
                ((px) obj12).a.j.add(gVar);
            }
        }
        ArrayList arrayList19 = new ArrayList();
        ArrayList arrayList20 = new ArrayList();
        int size16 = arrayList3.size();
        int i22 = 0;
        while (i22 < size16) {
            Object obj13 = arrayList3.get(i22);
            i22++;
            ap.A(((d) obj13).a.k, arrayList20);
        }
        boolean zIsEmpty = arrayList20.isEmpty();
        int size17 = arrayList3.size();
        boolean z2 = false;
        int i23 = 0;
        while (i23 < size17) {
            Object obj14 = arrayList3.get(i23);
            i23++;
            d dVar = (d) obj14;
            Context context = this.a.getContext();
            f0 f0Var6 = dVar.a;
            context.getClass();
            mc0 mc0VarB = dVar.b(context);
            if (mc0VarB != null) {
                if (mc0VarB.animator == null) {
                    arrayList19.add(dVar);
                } else {
                    Fragment fragment4 = f0Var6.c;
                    if (f0Var6.k.isEmpty()) {
                        if (f0Var6.a == ww1.GONE) {
                            f0Var6.i = false;
                        }
                        f0Var6.j.add(new e(dVar));
                        z2 = true;
                    } else if (FragmentManager.isLoggingEnabled(i)) {
                        Log.v(FragmentManager.TAG, "Ignoring Animator set on " + fragment4 + " as this Fragment was involved in a Transition.");
                    }
                }
            }
        }
        int i24 = 0;
        int size18 = arrayList19.size();
        while (i24 < size18) {
            Object obj15 = arrayList19.get(i24);
            i24++;
            d dVar2 = (d) obj15;
            f0 f0Var7 = dVar2.a;
            Fragment fragment5 = f0Var7.c;
            if (zIsEmpty) {
                if (!z2) {
                    f0Var7.j.add(new c(dVar2));
                } else if (FragmentManager.isLoggingEnabled(i)) {
                    Log.v(r3, "Ignoring Animation set on " + fragment5 + " as Animations cannot run alongside Animators.");
                }
            } else if (FragmentManager.isLoggingEnabled(i)) {
                Log.v(r3, "Ignoring Animation set on " + fragment5 + " as Animations cannot run alongside Transitions.");
            }
        }
    }
}
