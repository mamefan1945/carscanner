package androidx.window.embedding;

import android.graphics.Rect;
import android.util.ArrayMap;
import androidx.window.WindowSdkExtensions;
import androidx.window.embedding.o;
import androidx.window.extensions.core.util.function.Consumer;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;
import androidx.window.extensions.embedding.ActivityStackAttributes;
import androidx.window.extensions.embedding.ParentContainerInfo;
import androidx.window.layout.FoldingFeature;
import androidx.window.layout.WindowLayoutInfo;
import androidx.window.reflection.Consumer2;
import defpackage.cs;
import defpackage.ea1;
import defpackage.im0;
import defpackage.my1;
import defpackage.r2;
import defpackage.u91;
import defpackage.ug;
import defpackage.uo;
import defpackage.v20;
import defpackage.w30;
import defpackage.w91;
import defpackage.wa;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o {
    public final ActivityEmbeddingComponent a;
    public final d b;
    public Function1 d;
    public final ReentrantLock c = new ReentrantLock();
    public final ArrayMap e = new ArrayMap();
    public final ArrayMap f = new ArrayMap();
    public final ArrayMap g = new ArrayMap();
    public final ArrayMap h = new ArrayMap();

    public o(ActivityEmbeddingComponent activityEmbeddingComponent, d dVar) {
        this.a = activityEmbeddingComponent;
        this.b = dVar;
        WindowSdkExtensions.Companion.getInstance().a(8);
        activityEmbeddingComponent.setActivityStackAttributesCalculator(new w30());
        activityEmbeddingComponent.registerActivityStackCallback(new wa((byte) 2), new u91(new w91(this)));
    }

    public static final void b(String str, o oVar, r2 r2Var, List list) {
        list.getClass();
        ArrayList arrayList = new ArrayList();
        for (Object obj : list) {
            if (im0.c(((androidx.window.extensions.embedding.ActivityStack) obj).getTag(), str)) {
                arrayList.add(obj);
            }
        }
        if (arrayList.size() <= 1) {
            r2Var.accept(arrayList.isEmpty() ? new OverlayInfo(str, null, null) : oVar.g((androidx.window.extensions.embedding.ActivityStack) uo.G(arrayList)));
        } else {
            my1.k("There must be at most one overlay ActivityStack with ".concat(str));
        }
    }

    public static List d(List list) {
        ArrayList arrayList = new ArrayList();
        for (Object obj : list) {
            if (((androidx.window.extensions.embedding.ActivityStack) obj).getTag() != null) {
                arrayList.add(obj);
            }
        }
        return uo.X(arrayList);
    }

    public final void a(final String str, wa waVar, final r2 r2Var) {
        ReentrantLock reentrantLock = this.c;
        reentrantLock.lock();
        try {
            Consumer2 consumer2 = new Consumer2() { // from class: v91
                @Override // androidx.window.reflection.Consumer2
                public final void accept(Object obj) {
                    o.b(str, this, r2Var, (List) obj);
                }
            };
            this.h.put(r2Var, consumer2);
            this.a.registerActivityStackCallback(waVar, consumer2);
        } finally {
            reentrantLock.unlock();
        }
    }

    public final void c(Set set) {
        if (set.isEmpty()) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        Set setKeySet = this.g.keySet();
        setKeySet.getClass();
        Iterator it = set.iterator();
        while (it.hasNext()) {
            String str = (String) it.next();
            if (!setKeySet.contains(str) && this.a.getActivityStackToken(str) == null) {
                arrayList.add(str);
            }
        }
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            String str2 = (String) obj;
            this.e.remove(str2);
            this.f.remove(str2);
        }
    }

    public final void e(r2 r2Var) {
        ReentrantLock reentrantLock = this.c;
        reentrantLock.lock();
        try {
            Consumer consumer = (Consumer) this.h.remove(r2Var);
            if (consumer != null) {
                this.a.unregisterActivityStackCallback(consumer);
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    public final ActivityStackAttributes f(OverlayAttributes overlayAttributes, ParentContainerInfo parentContainerInfo) {
        int iMin;
        int i;
        int i2;
        int iMin2;
        ug ugVarA;
        ActivityStackAttributes.Builder builder = new ActivityStackAttributes.Builder();
        EmbeddingBounds.Companion companion = EmbeddingBounds.Companion;
        EmbeddingBounds bounds = overlayAttributes.getBounds();
        ea1 ea1VarF = d.f(parentContainerInfo);
        companion.getClass();
        bounds.getClass();
        ug ugVar = ea1VarF.a;
        WindowLayoutInfo windowLayoutInfo = ea1VarF.b;
        EmbeddingBounds.Dimension width = bounds.getWidth();
        EmbeddingBounds.Dimension dimension = EmbeddingBounds.Dimension.DIMENSION_EXPANDED;
        if (im0.c(width, dimension) && im0.c(bounds.getHeight(), dimension)) {
            ug.Companion.getClass();
            ugVarA = ug.e;
        } else {
            EmbeddingBounds embeddingBounds = new EmbeddingBounds(bounds.getAlignment(), bounds.c(windowLayoutInfo) ? EmbeddingBounds.Dimension.Companion.ratio(0.5f) : bounds.getWidth(), bounds.b(windowLayoutInfo) ? EmbeddingBounds.Dimension.Companion.ratio(0.5f) : bounds.getHeight());
            int iB = ugVar.b();
            boolean zC = embeddingBounds.c(windowLayoutInfo);
            EmbeddingBounds.Dimension dimension2 = embeddingBounds.b;
            EmbeddingBounds.Dimension dimensionRatio = zC ? EmbeddingBounds.Dimension.Companion.ratio(0.5f) : dimension2;
            boolean z = dimensionRatio instanceof j;
            EmbeddingBounds.Alignment alignment = embeddingBounds.a;
            if (z) {
                iMin = (int) (((j) dimensionRatio).b * iB);
            } else if (dimensionRatio instanceof i) {
                iMin = Math.min(iB, ((i) dimensionRatio).b);
            } else {
                if (!im0.c(dimensionRatio, EmbeddingBounds.Dimension.DIMENSION_HINGE)) {
                    v20.k(dimension2, "Unhandled width dimension=");
                    return null;
                }
                FoldingFeature foldingFeatureA = EmbeddingBounds.a(windowLayoutInfo);
                foldingFeatureA.getClass();
                Rect bounds2 = foldingFeatureA.getBounds();
                if (alignment.equals(EmbeddingBounds.Alignment.ALIGN_LEFT)) {
                    iMin = bounds2.left - ugVar.a;
                } else {
                    if (!alignment.equals(EmbeddingBounds.Alignment.ALIGN_RIGHT)) {
                        throw new IllegalStateException("Unhandled condition to get height in pixel! embeddingBounds=" + embeddingBounds + " taskBounds=" + ugVar + " windowLayoutInfo=" + windowLayoutInfo);
                    }
                    iMin = ugVar.c - bounds2.right;
                }
            }
            int iA = ugVar.a();
            EmbeddingBounds.Dimension dimensionRatio2 = embeddingBounds.b(windowLayoutInfo) ? EmbeddingBounds.Dimension.Companion.ratio(0.5f) : embeddingBounds.c;
            if (dimensionRatio2 instanceof j) {
                iMin2 = (int) (((j) dimensionRatio2).b * iA);
            } else if (dimensionRatio2 instanceof i) {
                iMin2 = Math.min(iA, ((i) dimensionRatio2).b);
            } else {
                if (!im0.c(dimensionRatio2, EmbeddingBounds.Dimension.DIMENSION_HINGE)) {
                    v20.k(dimension2, "Unhandled width dimension=");
                    return null;
                }
                FoldingFeature foldingFeatureA2 = EmbeddingBounds.a(windowLayoutInfo);
                foldingFeatureA2.getClass();
                Rect bounds3 = foldingFeatureA2.getBounds();
                if (alignment.equals(EmbeddingBounds.Alignment.ALIGN_TOP)) {
                    i = bounds3.top;
                    i2 = ugVar.b;
                } else {
                    if (!alignment.equals(EmbeddingBounds.Alignment.ALIGN_BOTTOM)) {
                        throw new IllegalStateException("Unhandled condition to get height in pixel! embeddingBounds=" + embeddingBounds + " taskBounds=" + ugVar + " windowLayoutInfo=" + windowLayoutInfo);
                    }
                    i = ugVar.d;
                    i2 = bounds3.bottom;
                }
                iMin2 = i - i2;
            }
            int iB2 = ugVar.b();
            int iA2 = ugVar.a();
            if (iMin == iB2 && iMin2 == iA2) {
                ug.Companion.getClass();
                ugVarA = ug.e;
            } else {
                ug ugVar2 = new ug(0, 0, iMin, iMin2);
                EmbeddingBounds.Alignment alignment2 = bounds.getAlignment();
                if (im0.c(alignment2, EmbeddingBounds.Alignment.ALIGN_TOP)) {
                    ugVarA = EmbeddingBounds.Companion.a(ugVar2, (iB2 - iMin) / 2, 0);
                } else if (im0.c(alignment2, EmbeddingBounds.Alignment.ALIGN_LEFT)) {
                    ugVarA = EmbeddingBounds.Companion.a(ugVar2, 0, (iA2 - iMin2) / 2);
                } else if (im0.c(alignment2, EmbeddingBounds.Alignment.ALIGN_BOTTOM)) {
                    ugVarA = EmbeddingBounds.Companion.a(ugVar2, (iB2 - iMin) / 2, iA2 - iMin2);
                } else {
                    if (!im0.c(alignment2, EmbeddingBounds.Alignment.ALIGN_RIGHT)) {
                        cs.a(bounds.getAlignment(), "Unknown alignment: ");
                        return null;
                    }
                    ugVarA = EmbeddingBounds.Companion.a(ugVar2, iB2 - iMin, (iA2 - iMin2) / 2);
                }
            }
        }
        ugVarA.getClass();
        ActivityStackAttributes activityStackAttributesBuild = builder.setRelativeBounds(new Rect(ugVarA.a, ugVarA.b, ugVarA.c, ugVarA.d)).setWindowAttributes(this.b.t()).build();
        activityStackAttributesBuild.getClass();
        return activityStackAttributesBuild;
    }

    public final OverlayInfo g(androidx.window.extensions.embedding.ActivityStack activityStack) {
        String tag = activityStack.getTag();
        tag.getClass();
        String tag2 = activityStack.getTag();
        tag2.getClass();
        return new OverlayInfo(tag, (OverlayAttributes) this.f.get(tag2), this.b.g(activityStack));
    }

    public final void h(String str, OverlayAttributes overlayAttributes) {
        androidx.window.extensions.embedding.ActivityStack.Token activityStackToken;
        ReentrantLock reentrantLock = this.c;
        reentrantLock.lock();
        try {
            androidx.window.extensions.embedding.ActivityStack activityStack = (androidx.window.extensions.embedding.ActivityStack) this.g.get(str);
            if (activityStack == null || (activityStackToken = activityStack.getActivityStackToken()) == null) {
                activityStackToken = this.a.getActivityStackToken(str);
                if (activityStackToken == null) {
                    return;
                }
            }
            ActivityEmbeddingComponent activityEmbeddingComponent = this.a;
            ParentContainerInfo parentContainerInfo = activityEmbeddingComponent.getParentContainerInfo(activityStackToken);
            parentContainerInfo.getClass();
            activityEmbeddingComponent.updateActivityStackAttributes(activityStackToken, f(overlayAttributes, parentContainerInfo));
            this.e.put(str, overlayAttributes);
            this.f.put(str, overlayAttributes);
        } finally {
            reentrantLock.unlock();
        }
    }
}
