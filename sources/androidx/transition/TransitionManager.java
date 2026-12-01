package androidx.transition;

import android.os.Build;
import android.view.ViewGroup;
import defpackage.ib;
import defpackage.jj1;
import defpackage.mg1;
import defpackage.x42;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TransitionManager {
    public static final AutoTransition c = new AutoTransition();
    public static final ThreadLocal d = new ThreadLocal();
    public static final ArrayList e = new ArrayList();
    public final ib a = new ib(0);
    public final ib b = new ib(0);

    public static void a(Scene scene, Transition transition) {
        ViewGroup sceneRoot = scene.getSceneRoot();
        ArrayList arrayList = e;
        if (arrayList.contains(sceneRoot)) {
            return;
        }
        Scene currentScene = Scene.getCurrentScene(sceneRoot);
        if (transition == null) {
            if (currentScene != null) {
                currentScene.exit();
            }
            scene.enter();
            return;
        }
        arrayList.add(sceneRoot);
        Transition transitionMo12clone = transition.mo12clone();
        if (currentScene != null && currentScene.b > 0) {
            transitionMo12clone.n();
        }
        d(sceneRoot, transitionMo12clone);
        scene.enter();
        c(sceneRoot, transitionMo12clone);
    }

    public static ib b() {
        ib ibVar;
        ThreadLocal threadLocal = d;
        WeakReference weakReference = (WeakReference) threadLocal.get();
        if (weakReference != null && (ibVar = (ib) weakReference.get()) != null) {
            return ibVar;
        }
        ib ibVar2 = new ib(0);
        threadLocal.set(new WeakReference(ibVar2));
        return ibVar2;
    }

    public static void beginDelayedTransition(ViewGroup viewGroup, Transition transition) {
        ArrayList arrayList = e;
        if (arrayList.contains(viewGroup) || !viewGroup.isLaidOut()) {
            return;
        }
        arrayList.add(viewGroup);
        if (transition == null) {
            transition = c;
        }
        Transition transitionMo12clone = transition.mo12clone();
        d(viewGroup, transitionMo12clone);
        viewGroup.setTag(mg1.transition_current_scene, null);
        c(viewGroup, transitionMo12clone);
    }

    public static void c(ViewGroup viewGroup, Transition transition) {
        if (transition == null || viewGroup == null) {
            return;
        }
        n nVar = new n();
        nVar.a = transition;
        nVar.b = viewGroup;
        viewGroup.addOnAttachStateChangeListener(nVar);
        viewGroup.getViewTreeObserver().addOnPreDrawListener(nVar);
    }

    public static TransitionSeekController controlDelayedTransition(ViewGroup viewGroup, Transition transition) {
        ArrayList arrayList = e;
        if (!arrayList.contains(viewGroup) && viewGroup.isLaidOut() && Build.VERSION.SDK_INT >= 34) {
            if (transition.isSeekingSupported()) {
                arrayList.add(viewGroup);
                Transition transitionMo12clone = transition.mo12clone();
                TransitionSet transitionSet = new TransitionSet();
                transitionSet.addTransition(transitionMo12clone);
                d(viewGroup, transitionSet);
                viewGroup.setTag(mg1.transition_current_scene, null);
                c(viewGroup, transitionSet);
                viewGroup.invalidate();
                x42 x42Var = new x42(transitionSet);
                transitionSet.J = x42Var;
                transitionSet.addListener(x42Var);
                return transitionSet.J;
            }
            jj1.h("The Transition must support seeking.");
        }
        return null;
    }

    public static TransitionSeekController createSeekController(Scene scene, Transition transition) {
        ViewGroup sceneRoot = scene.getSceneRoot();
        if (!transition.isSeekingSupported()) {
            jj1.h("The Transition must support seeking.");
            return null;
        }
        ArrayList arrayList = e;
        if (arrayList.contains(sceneRoot)) {
            return null;
        }
        Scene currentScene = Scene.getCurrentScene(sceneRoot);
        if (!sceneRoot.isLaidOut() || Build.VERSION.SDK_INT < 34) {
            if (currentScene != null) {
                currentScene.exit();
            }
            scene.enter();
            return null;
        }
        arrayList.add(sceneRoot);
        Transition transitionMo12clone = transition.mo12clone();
        TransitionSet transitionSet = new TransitionSet();
        transitionSet.addTransition(transitionMo12clone);
        if (currentScene != null && currentScene.b > 0) {
            transitionSet.n();
        }
        d(sceneRoot, transitionSet);
        scene.enter();
        c(sceneRoot, transitionSet);
        x42 x42Var = new x42(transitionSet);
        transitionSet.J = x42Var;
        transitionSet.addListener(x42Var);
        return transitionSet.J;
    }

    public static void d(ViewGroup viewGroup, Transition transition) {
        ArrayList arrayList = (ArrayList) b().get(viewGroup);
        if (arrayList != null && arrayList.size() > 0) {
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                ((Transition) obj).pause(viewGroup);
            }
        }
        if (transition != null) {
            transition.d(viewGroup, true);
        }
        Scene currentScene = Scene.getCurrentScene(viewGroup);
        if (currentScene != null) {
            currentScene.exit();
        }
    }

    public static void endTransitions(ViewGroup viewGroup) {
        e.remove(viewGroup);
        ArrayList arrayList = (ArrayList) b().get(viewGroup);
        if (arrayList == null || arrayList.isEmpty()) {
            return;
        }
        ArrayList arrayList2 = new ArrayList(arrayList);
        for (int size = arrayList2.size() - 1; size >= 0; size--) {
            ((Transition) arrayList2.get(size)).g(viewGroup);
        }
    }

    public static void go(Scene scene) {
        a(scene, c);
    }

    public void setTransition(Scene scene, Scene scene2, Transition transition) {
        ib ibVar = this.b;
        ib ibVar2 = (ib) ibVar.get(scene2);
        if (ibVar2 == null) {
            ibVar2 = new ib(0);
            ibVar.put(scene2, ibVar2);
        }
        ibVar2.put(scene, transition);
    }

    public void transitionTo(Scene scene) {
        Transition transition;
        ib ibVar;
        Scene currentScene = Scene.getCurrentScene(scene.getSceneRoot());
        if ((currentScene == null || (ibVar = (ib) this.b.get(scene)) == null || (transition = (Transition) ibVar.get(currentScene)) == null) && (transition = (Transition) this.a.get(scene)) == null) {
            transition = c;
        }
        a(scene, transition);
    }

    public static void go(Scene scene, Transition transition) {
        a(scene, transition);
    }

    public void setTransition(Scene scene, Transition transition) {
        this.a.put(scene, transition);
    }

    public static void beginDelayedTransition(ViewGroup viewGroup) {
        beginDelayedTransition(viewGroup, null);
    }
}
