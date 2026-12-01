package com.google.android.play.core.tasks;

import defpackage.cs;
import java.util.Collection;
import java.util.Iterator;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Tasks {
    private Tasks() {
    }

    public static <ResultT> ResultT await(Task<ResultT> task, long j, TimeUnit timeUnit) throws TimeoutException {
        if (task == null) {
            cs.h("Task must not be null");
            return null;
        }
        if (timeUnit == null) {
            cs.h("TimeUnit must not be null");
            return null;
        }
        if (task.isComplete()) {
            return (ResultT) zzc(task);
        }
        zzo zzoVar = new zzo(null);
        zzd(task, zzoVar);
        if (zzoVar.zzb(j, timeUnit)) {
            return (ResultT) zzc(task);
        }
        throw new TimeoutException("Timed out waiting for Task");
    }

    public static Task<Void> whenAll(Collection<? extends Task<?>> collection) {
        if (collection.isEmpty()) {
            return zzb(null);
        }
        Iterator<? extends Task<?>> it = collection.iterator();
        while (it.hasNext()) {
            if (it.next() == null) {
                cs.h("null tasks are not accepted");
                return null;
            }
        }
        zzm zzmVar = new zzm();
        zzq zzqVar = new zzq(collection.size(), zzmVar);
        Iterator<? extends Task<?>> it2 = collection.iterator();
        while (it2.hasNext()) {
            zzd(it2.next(), zzqVar);
        }
        return zzmVar;
    }

    public static Task zza(Exception exc) {
        zzm zzmVar = new zzm();
        zzmVar.zza(exc);
        return zzmVar;
    }

    public static Task zzb(Object obj) {
        zzm zzmVar = new zzm();
        zzmVar.zzb(obj);
        return zzmVar;
    }

    private static Object zzc(Task task) throws ExecutionException {
        if (task.isSuccessful()) {
            return task.getResult();
        }
        throw new ExecutionException(task.getException());
    }

    private static void zzd(Task task, zzp zzpVar) {
        Executor executor = TaskExecutors.zza;
        task.addOnSuccessListener(executor, zzpVar);
        task.addOnFailureListener(executor, zzpVar);
    }

    public static <ResultT> ResultT await(Task<ResultT> task) throws InterruptedException {
        if (task != null) {
            if (task.isComplete()) {
                return (ResultT) zzc(task);
            }
            zzo zzoVar = new zzo(null);
            zzd(task, zzoVar);
            zzoVar.zza();
            return (ResultT) zzc(task);
        }
        cs.h("Task must not be null");
        return null;
    }
}
