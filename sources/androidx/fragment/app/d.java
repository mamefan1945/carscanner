package androidx.fragment.app;

import android.R;
import android.animation.Animator;
import android.animation.AnimatorInflater;
import android.content.Context;
import android.content.res.Resources;
import android.view.ViewGroup;
import android.view.animation.Animation;
import android.view.animation.AnimationUtils;
import defpackage.d72;
import defpackage.hf1;
import defpackage.mc0;
import defpackage.wg1;
import defpackage.ww1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends f {
    public final boolean b;
    public boolean c;
    public mc0 d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public d(f0 f0Var, boolean z) {
        super(f0Var);
        f0Var.getClass();
        this.b = z;
    }

    /* JADX WARN: Code duplicated, block: B:74:0x00ee A[Catch: RuntimeException -> 0x00f4, TRY_LEAVE, TryCatch #2 {RuntimeException -> 0x00f4, blocks: (B:72:0x00e8, B:74:0x00ee), top: B:85:0x00e8 }] */
    public final mc0 b(Context context) {
        int enterAnim;
        mc0 mc0Var;
        Animator animatorLoadAnimator;
        int iZ;
        if (this.c) {
            return this.d;
        }
        f0 f0Var = this.a;
        Fragment fragment = f0Var.c;
        boolean z = f0Var.a == ww1.VISIBLE;
        int nextTransition = fragment.getNextTransition();
        if (this.b) {
            enterAnim = z ? fragment.getPopEnterAnim() : fragment.getPopExitAnim();
        } else {
            enterAnim = z ? fragment.getEnterAnim() : fragment.getExitAnim();
        }
        fragment.setAnimations(0, 0, 0, 0);
        ViewGroup viewGroup = fragment.mContainer;
        mc0 mc0Var2 = null;
        if (viewGroup != null) {
            int i = wg1.visible_removing_fragment_view_tag;
            if (viewGroup.getTag(i) != null) {
                fragment.mContainer.setTag(i, null);
            }
        }
        ViewGroup viewGroup2 = fragment.mContainer;
        if (viewGroup2 == null || viewGroup2.getLayoutTransition() == null) {
            Animation animationOnCreateAnimation = fragment.onCreateAnimation(nextTransition, z, enterAnim);
            if (animationOnCreateAnimation != null) {
                mc0Var2 = new mc0(animationOnCreateAnimation);
            } else {
                Animator animatorOnCreateAnimator = fragment.onCreateAnimator(nextTransition, z, enterAnim);
                if (animatorOnCreateAnimator != null) {
                    mc0Var2 = new mc0(animatorOnCreateAnimator);
                } else {
                    if (enterAnim == 0 && nextTransition != 0) {
                        if (nextTransition == 4097) {
                            iZ = z ? hf1.fragment_open_enter : hf1.fragment_open_exit;
                        } else if (nextTransition == 8194) {
                            iZ = z ? hf1.fragment_close_enter : hf1.fragment_close_exit;
                        } else if (nextTransition == 8197) {
                            iZ = z ? d72.z(context, R.attr.activityCloseEnterAnimation) : d72.z(context, R.attr.activityCloseExitAnimation);
                        } else if (nextTransition == 4099) {
                            iZ = z ? hf1.fragment_fade_enter : hf1.fragment_fade_exit;
                        } else if (nextTransition != 4100) {
                            iZ = -1;
                        } else {
                            iZ = z ? d72.z(context, R.attr.activityOpenEnterAnimation) : d72.z(context, R.attr.activityOpenExitAnimation);
                        }
                        enterAnim = iZ;
                    }
                    if (enterAnim != 0) {
                        boolean zEquals = "anim".equals(context.getResources().getResourceTypeName(enterAnim));
                        if (zEquals) {
                            try {
                                Animation animationLoadAnimation = AnimationUtils.loadAnimation(context, enterAnim);
                                if (animationLoadAnimation != null) {
                                    mc0Var = new mc0(animationLoadAnimation);
                                    mc0Var2 = mc0Var;
                                }
                            } catch (Resources.NotFoundException e) {
                                throw e;
                            } catch (RuntimeException unused) {
                                try {
                                    animatorLoadAnimator = AnimatorInflater.loadAnimator(context, enterAnim);
                                    if (animatorLoadAnimator != null) {
                                        mc0Var = new mc0(animatorLoadAnimator);
                                        mc0Var2 = mc0Var;
                                    }
                                } catch (RuntimeException e2) {
                                    if (zEquals) {
                                        throw e2;
                                    }
                                    Animation animationLoadAnimation2 = AnimationUtils.loadAnimation(context, enterAnim);
                                    if (animationLoadAnimation2 != null) {
                                        mc0Var2 = new mc0(animationLoadAnimation2);
                                    }
                                }
                            }
                        } else {
                            animatorLoadAnimator = AnimatorInflater.loadAnimator(context, enterAnim);
                            if (animatorLoadAnimator != null) {
                                mc0Var = new mc0(animatorLoadAnimator);
                                mc0Var2 = mc0Var;
                            }
                        }
                    }
                }
            }
        }
        this.d = mc0Var2;
        this.c = true;
        return mc0Var2;
    }
}
