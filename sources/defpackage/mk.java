package defpackage;

import android.view.View;
import android.view.ViewTreeObserver;
import android.view.accessibility.AccessibilityManager;
import androidx.appcompat.view.menu.f;
import androidx.core.view.ViewCompat;
import com.bumptech.glide.request.Request;
import com.bumptech.glide.request.target.CustomViewTarget;
import com.bumptech.glide.request.target.ViewTarget;
import com.google.android.material.search.SearchBar;
import com.google.android.material.textfield.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mk implements View.OnAttachStateChangeListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ mk(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewAttachedToWindow(View view) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                break;
            case 1:
                Request request = ((CustomViewTarget) obj).getRequest();
                if (request != null && request.isCleared()) {
                    request.begin();
                    break;
                }
                break;
            case 2:
                b bVar = (b) obj;
                AccessibilityManager accessibilityManager = bVar.t;
                if (bVar.u != null && accessibilityManager != null && ViewCompat.isAttachedToWindow(bVar)) {
                    accessibilityManager.addTouchExplorationStateChangeListener(new p0(bVar.u));
                    break;
                }
                break;
            case 3:
                View view2 = (View) obj;
                view2.removeOnAttachStateChangeListener(this);
                ViewCompat.requestApplyInsets(view2);
                break;
            case 4:
                SearchBar searchBar = (SearchBar) obj;
                searchBar.k0.addTouchExplorationStateChangeListener(new p0(searchBar.l0));
                break;
            case 5:
                break;
            default:
                Request request2 = ((ViewTarget) obj).getRequest();
                if (request2 != null && request2.isCleared()) {
                    request2.begin();
                    break;
                }
                break;
        }
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewDetachedFromWindow(View view) {
        AccessibilityManager accessibilityManager;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                androidx.appcompat.view.menu.b bVar = (androidx.appcompat.view.menu.b) obj;
                ViewTreeObserver viewTreeObserver = bVar.x;
                if (viewTreeObserver != null) {
                    if (!viewTreeObserver.isAlive()) {
                        bVar.x = view.getViewTreeObserver();
                    }
                    bVar.x.removeGlobalOnLayoutListener(bVar.i);
                }
                view.removeOnAttachStateChangeListener(this);
                break;
            case 1:
                CustomViewTarget customViewTarget = (CustomViewTarget) obj;
                Request request = customViewTarget.getRequest();
                if (request != null) {
                    customViewTarget.c = true;
                    request.clear();
                    customViewTarget.c = false;
                }
                break;
            case 2:
                b bVar2 = (b) obj;
                o2 o2Var = bVar2.u;
                if (o2Var != null && (accessibilityManager = bVar2.t) != null) {
                    accessibilityManager.removeTouchExplorationStateChangeListener(new p0(o2Var));
                    break;
                }
                break;
            case 3:
                break;
            case 4:
                SearchBar searchBar = (SearchBar) obj;
                searchBar.k0.removeTouchExplorationStateChangeListener(new p0(searchBar.l0));
                break;
            case 5:
                f fVar = (f) obj;
                ViewTreeObserver viewTreeObserver2 = fVar.o;
                if (viewTreeObserver2 != null) {
                    if (!viewTreeObserver2.isAlive()) {
                        fVar.o = view.getViewTreeObserver();
                    }
                    fVar.o.removeGlobalOnLayoutListener(fVar.i);
                }
                view.removeOnAttachStateChangeListener(this);
                break;
            default:
                ViewTarget viewTarget = (ViewTarget) obj;
                Request request2 = viewTarget.getRequest();
                if (request2 != null) {
                    viewTarget.d = true;
                    request2.clear();
                    viewTarget.d = false;
                }
                break;
        }
    }

    private final void a(View view) {
    }

    private final void b(View view) {
    }

    private final void c(View view) {
    }
}
