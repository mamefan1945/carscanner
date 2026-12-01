package defpackage;

import java.io.Serializable;
import java.util.List;
import java.util.Map;
import kotlin.reflect.KCallable;
import kotlin.reflect.KType;
import kotlin.reflect.KVisibility;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ui implements KCallable, Serializable {
    public static final Object NO_RECEIVER = ti.a;
    public transient KCallable a;
    public final Class b;
    public final String c;
    public final String d;
    public final boolean e;
    protected final Object receiver;

    public ui(Object obj, Class cls, String str, String str2, boolean z) {
        this.receiver = obj;
        this.b = cls;
        this.c = str;
        this.d = str2;
        this.e = z;
    }

    public KCallable b() {
        KCallable kCallable = this.a;
        if (kCallable != null) {
            return kCallable;
        }
        KCallable kCallableD = d();
        this.a = kCallableD;
        return kCallableD;
    }

    @Override // kotlin.reflect.KCallable
    public final Object call(Object... objArr) {
        return f().call(objArr);
    }

    @Override // kotlin.reflect.KCallable
    public final Object callBy(Map map) {
        return f().callBy(map);
    }

    public KCallable d() {
        pj1.a.getClass();
        return this;
    }

    public final jn e() {
        boolean z = this.e;
        Class cls = this.b;
        if (!z) {
            return pj1.a(cls);
        }
        pj1.a.getClass();
        return new y91(cls);
    }

    public KCallable f() {
        KCallable kCallableB = b();
        if (kCallableB != this) {
            return kCallableB;
        }
        throw new vt();
    }

    @Override // kotlin.reflect.KAnnotatedElement
    public final List getAnnotations() {
        return f().getAnnotations();
    }

    @Override // kotlin.reflect.KCallable
    public final String getName() {
        return this.c;
    }

    @Override // kotlin.reflect.KCallable
    public final List getParameters() {
        return f().getParameters();
    }

    @Override // kotlin.reflect.KCallable
    public final KType getReturnType() {
        return f().getReturnType();
    }

    @Override // kotlin.reflect.KCallable
    public final List getTypeParameters() {
        return f().getTypeParameters();
    }

    @Override // kotlin.reflect.KCallable
    public final KVisibility getVisibility() {
        return f().getVisibility();
    }

    @Override // kotlin.reflect.KCallable
    public final boolean isAbstract() {
        return f().isAbstract();
    }

    @Override // kotlin.reflect.KCallable
    public final boolean isFinal() {
        return f().isFinal();
    }

    @Override // kotlin.reflect.KCallable
    public final boolean isOpen() {
        return f().isOpen();
    }

    @Override // kotlin.reflect.KCallable
    public boolean isSuspend() {
        return f().isSuspend();
    }
}
