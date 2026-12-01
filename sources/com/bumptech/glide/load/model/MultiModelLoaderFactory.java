package com.bumptech.glide.load.model;

import com.bumptech.glide.Registry;
import com.bumptech.glide.util.Preconditions;
import defpackage.d21;
import defpackage.e21;
import defpackage.fc1;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MultiModelLoaderFactory {
    public static final e21 e = new e21();
    public static final j f = new j();
    public final ArrayList a;
    public final e21 b;
    public final HashSet c;
    public final fc1 d;

    public MultiModelLoaderFactory(fc1 fc1Var, e21 e21Var) {
        this.a = new ArrayList();
        this.c = new HashSet();
        this.d = fc1Var;
        this.b = e21Var;
    }

    public final synchronized void a(Class cls, Class cls2, ModelLoaderFactory modelLoaderFactory) {
        d21 d21Var = new d21(cls, cls2, modelLoaderFactory);
        ArrayList arrayList = this.a;
        arrayList.add(arrayList.size(), d21Var);
    }

    public final synchronized ArrayList b(Class cls) {
        ArrayList arrayList;
        arrayList = new ArrayList();
        ArrayList arrayList2 = this.a;
        int size = arrayList2.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList2.get(i);
            i++;
            d21 d21Var = (d21) obj;
            if (!arrayList.contains(d21Var.b) && d21Var.a.isAssignableFrom(cls)) {
                arrayList.add(d21Var.b);
            }
        }
        return arrayList;
    }

    public synchronized <Model, Data> ModelLoader<Model, Data> build(Class<Model> cls, Class<Data> cls2) {
        try {
            ArrayList arrayList = new ArrayList();
            ArrayList arrayList2 = this.a;
            int size = arrayList2.size();
            boolean z = false;
            int i = 0;
            while (true) {
                boolean z2 = true;
                if (i >= size) {
                    break;
                }
                Object obj = arrayList2.get(i);
                i++;
                d21 d21Var = (d21) obj;
                if (this.c.contains(d21Var)) {
                    z = true;
                } else {
                    if (!d21Var.a.isAssignableFrom(cls) || !d21Var.b.isAssignableFrom(cls2)) {
                        z2 = false;
                    }
                    if (z2) {
                        this.c.add(d21Var);
                        arrayList.add(build(d21Var));
                        this.c.remove(d21Var);
                    }
                }
            }
            if (arrayList.size() > 1) {
                e21 e21Var = this.b;
                fc1 fc1Var = this.d;
                e21Var.getClass();
                return new i(arrayList, fc1Var);
            }
            if (arrayList.size() == 1) {
                return (ModelLoader) arrayList.get(0);
            }
            if (!z) {
                throw new Registry.NoModelLoaderAvailableException((Class<?>) cls, (Class<?>) cls2);
            }
            return f;
        } catch (Throwable th) {
            this.c.clear();
            throw th;
        }
    }

    public final synchronized void c(Class cls, Class cls2, ModelLoaderFactory modelLoaderFactory) {
        this.a.add(0, new d21(cls, cls2, modelLoaderFactory));
    }

    public final synchronized ArrayList d(Class cls, Class cls2) {
        ArrayList arrayList;
        arrayList = new ArrayList();
        Iterator it = this.a.iterator();
        while (it.hasNext()) {
            d21 d21Var = (d21) it.next();
            if (d21Var.a.isAssignableFrom(cls) && d21Var.b.isAssignableFrom(cls2)) {
                it.remove();
                arrayList.add(d21Var.c);
            }
        }
        return arrayList;
    }

    public final synchronized ArrayList e(Class cls, Class cls2, ModelLoaderFactory modelLoaderFactory) {
        ArrayList arrayListD;
        arrayListD = d(cls, cls2);
        a(cls, cls2, modelLoaderFactory);
        return arrayListD;
    }

    public MultiModelLoaderFactory(fc1 fc1Var) {
        this(fc1Var, e);
    }

    public synchronized <Model> List<ModelLoader<Model, ?>> build(Class<Model> cls) {
        ArrayList arrayList;
        try {
            arrayList = new ArrayList();
            ArrayList arrayList2 = this.a;
            int size = arrayList2.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList2.get(i);
                i++;
                d21 d21Var = (d21) obj;
                if (!this.c.contains(d21Var) && d21Var.a.isAssignableFrom(cls)) {
                    this.c.add(d21Var);
                    arrayList.add(build(d21Var));
                    this.c.remove(d21Var);
                }
            }
        } catch (Throwable th) {
            this.c.clear();
            throw th;
        }
        return arrayList;
    }

    private <Model, Data> ModelLoader<Model, Data> build(d21 d21Var) {
        return (ModelLoader) Preconditions.checkNotNull(d21Var.c.build(this));
    }
}
