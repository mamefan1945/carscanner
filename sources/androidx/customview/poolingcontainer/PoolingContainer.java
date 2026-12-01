package androidx.customview.poolingcontainer;

import android.view.View;
import android.view.ViewGroup;
import defpackage.ac2;
import defpackage.ec1;
import defpackage.pl0;
import defpackage.ss1;
import defpackage.ts1;
import defpackage.vg1;
import defpackage.zb2;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PoolingContainer {
    public static final int a = vg1.pooling_container_listener_holder_tag;
    public static final int b = vg1.is_pooling_container_tag;

    public static final ec1 a(View view) {
        int i = a;
        ec1 ec1Var = (ec1) view.getTag(i);
        if (ec1Var != null) {
            return ec1Var;
        }
        ec1 ec1Var2 = new ec1();
        view.setTag(i, ec1Var2);
        return ec1Var2;
    }

    public static final void addPoolingContainerListener(View view, PoolingContainerListener poolingContainerListener) {
        view.getClass();
        poolingContainerListener.getClass();
        a(view).a.add(poolingContainerListener);
    }

    public static final void callPoolingContainerOnRelease(View view) {
        view.getClass();
        zb2 zb2Var = new zb2(view, null);
        ss1 ss1Var = new ss1();
        ss1Var.d = pl0.d(ss1Var, ss1Var, zb2Var);
        while (ss1Var.hasNext()) {
            ArrayList arrayList = a((View) ss1Var.next()).a;
            int size = arrayList.size();
            while (true) {
                size--;
                if (-1 < size) {
                    ((PoolingContainerListener) arrayList.get(size)).a();
                }
            }
        }
    }

    public static final void callPoolingContainerOnReleaseForChildren(ViewGroup viewGroup) {
        viewGroup.getClass();
        int i = 0;
        while (true) {
            if (!(i < viewGroup.getChildCount())) {
                return;
            }
            int i2 = i + 1;
            View childAt = viewGroup.getChildAt(i);
            if (childAt == null) {
                throw new IndexOutOfBoundsException();
            }
            ArrayList arrayList = a(childAt).a;
            for (int size = arrayList.size() - 1; -1 < size; size--) {
                ((PoolingContainerListener) arrayList.get(size)).a();
            }
            i = i2;
        }
    }

    public static final boolean isPoolingContainer(View view) {
        view.getClass();
        Object tag = view.getTag(b);
        Boolean bool = tag instanceof Boolean ? (Boolean) tag : null;
        if (bool != null) {
            return bool.booleanValue();
        }
        return false;
    }

    public static final boolean isWithinPoolingContainer(View view) {
        view.getClass();
        for (Object obj : ts1.G(view.getParent(), ac2.INSTANCE)) {
            if ((obj instanceof View) && isPoolingContainer((View) obj)) {
                return true;
            }
        }
        return false;
    }

    public static final void removePoolingContainerListener(View view, PoolingContainerListener poolingContainerListener) {
        view.getClass();
        poolingContainerListener.getClass();
        a(view).a.remove(poolingContainerListener);
    }

    public static final void setPoolingContainer(View view, boolean z) {
        view.getClass();
        view.setTag(b, Boolean.valueOf(z));
    }
}
