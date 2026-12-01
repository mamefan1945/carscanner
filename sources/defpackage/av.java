package defpackage;

import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import com.bumptech.glide.request.target.SizeReadyCallback;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class av implements ViewTreeObserver.OnPreDrawListener {
    public final /* synthetic */ byte a = 0;
    public final Object b;

    public av(bv bvVar) {
        this.b = new WeakReference(bvVar);
    }

    @Override // android.view.ViewTreeObserver.OnPreDrawListener
    public final boolean onPreDraw() {
        View view;
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                if (Log.isLoggable("CustomViewTarget", 2)) {
                    Log.v("CustomViewTarget", "OnGlobalLayoutListener called attachStateListener=" + this);
                }
                bv bvVar = (bv) ((WeakReference) obj).get();
                if (bvVar != null) {
                    ArrayList arrayList = bvVar.b;
                    View view2 = bvVar.a;
                    if (!arrayList.isEmpty()) {
                        int paddingRight = view2.getPaddingRight() + view2.getPaddingLeft();
                        ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
                        int iA = bvVar.a(view2.getWidth(), layoutParams != null ? layoutParams.width : 0, paddingRight);
                        int paddingBottom = view2.getPaddingBottom() + view2.getPaddingTop();
                        ViewGroup.LayoutParams layoutParams2 = view2.getLayoutParams();
                        int iA2 = bvVar.a(view2.getHeight(), layoutParams2 != null ? layoutParams2.height : 0, paddingBottom);
                        if ((iA > 0 || iA == Integer.MIN_VALUE) && (iA2 > 0 || iA2 == Integer.MIN_VALUE)) {
                            ArrayList arrayList2 = new ArrayList(arrayList);
                            int size = arrayList2.size();
                            while (i < size) {
                                Object obj2 = arrayList2.get(i);
                                i++;
                                ((SizeReadyCallback) obj2).onSizeReady(iA, iA2);
                            }
                            ViewTreeObserver viewTreeObserver = view2.getViewTreeObserver();
                            if (viewTreeObserver.isAlive()) {
                                viewTreeObserver.removeOnPreDrawListener(bvVar.d);
                            }
                            bvVar.d = null;
                            arrayList.clear();
                        }
                    }
                }
                break;
            case 1:
                if (Log.isLoggable("ViewTarget", 2)) {
                    Log.v("ViewTarget", "OnGlobalLayoutListener called attachStateListener=" + this);
                }
                jd2 jd2Var = (jd2) ((WeakReference) obj).get();
                if (jd2Var != null) {
                    ArrayList arrayList3 = jd2Var.b;
                    View view3 = jd2Var.a;
                    if (!arrayList3.isEmpty()) {
                        int paddingRight2 = view3.getPaddingRight() + view3.getPaddingLeft();
                        ViewGroup.LayoutParams layoutParams3 = view3.getLayoutParams();
                        int iA3 = jd2Var.a(view3.getWidth(), layoutParams3 != null ? layoutParams3.width : 0, paddingRight2);
                        int paddingBottom2 = view3.getPaddingBottom() + view3.getPaddingTop();
                        ViewGroup.LayoutParams layoutParams4 = view3.getLayoutParams();
                        int iA4 = jd2Var.a(view3.getHeight(), layoutParams4 != null ? layoutParams4.height : 0, paddingBottom2);
                        if ((iA3 > 0 || iA3 == Integer.MIN_VALUE) && (iA4 > 0 || iA4 == Integer.MIN_VALUE)) {
                            ArrayList arrayList4 = new ArrayList(arrayList3);
                            int size2 = arrayList4.size();
                            while (i < size2) {
                                Object obj3 = arrayList4.get(i);
                                i++;
                                ((SizeReadyCallback) obj3).onSizeReady(iA3, iA4);
                            }
                            ViewTreeObserver viewTreeObserver2 = view3.getViewTreeObserver();
                            if (viewTreeObserver2.isAlive()) {
                                viewTreeObserver2.removeOnPreDrawListener(jd2Var.d);
                            }
                            jd2Var.d = null;
                            arrayList3.clear();
                        }
                    }
                }
                break;
            default:
                cg0 cg0Var = (cg0) obj;
                cg0Var.postInvalidateOnAnimation();
                ViewGroup viewGroup = cg0Var.a;
                if (viewGroup != null && (view = cg0Var.b) != null) {
                    viewGroup.endViewTransition(view);
                    cg0Var.a.postInvalidateOnAnimation();
                    cg0Var.a = null;
                    cg0Var.b = null;
                }
                break;
        }
        return true;
    }

    public av(cg0 cg0Var) {
        this.b = cg0Var;
    }

    public av(jd2 jd2Var) {
        this.b = new WeakReference(jd2Var);
    }
}
